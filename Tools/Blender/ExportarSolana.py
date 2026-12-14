"""Exporte a cena aberta do Blender em modo background, sem gravar o .blend.

blender -b Tools/Blender/Solana.blend --python-exit-code 1 --python Tools/Blender/ExportarSolana.py
Passe -- <arquivo.fbx> para inspecionar uma cópia fora de Assets.
"""
from pathlib import Path
import sys

import bmesh
import bpy
import numpy as np

ROOT = Path(__file__).resolve().parents[2]
DEFAULT = ROOT / "Assets/Mapas/Solana/Solana.fbx"


def closed_boxes(mesh):
    """Reconhece seis quadriláteros consecutivos que fecham uma caixa ortogonal."""
    coords = np.empty(len(mesh.vertices) * 3, dtype=np.float32)
    mesh.vertices.foreach_get("co", coords)
    coords = coords.reshape((-1, 3))
    corners = np.empty(len(mesh.loops), dtype=np.int32)
    mesh.loops.foreach_get("vertex_index", corners)
    start = np.empty(len(mesh.polygons), dtype=np.int32)
    mesh.polygons.foreach_get("loop_start", start)
    quads = np.flatnonzero(np.diff(start, append=len(corners)) == 4)
    if len(quads) < 6:
        return
    points = coords[corners[start[quads, None] + np.arange(4)]]
    lo, hi = points.min(axis=1), points.max(axis=1)
    flat = lo == hi
    valid = (flat.sum(axis=1) == 1)
    # Cada face contém os quatro cantos do seu retângulo, sem repetições.
    for v in range(4):
        valid &= ((points[:, v] == lo) | (points[:, v] == hi)).all(axis=1)
        for u in range(v):
            valid &= (points[:, u] != points[:, v]).any(axis=1)
    candidates = np.flatnonzero((quads[5:] - quads[:-5] == 5)
                                & np.logical_and.reduce([valid[k:k+len(valid)-5] for k in range(6)]))
    occupied = -1
    for i in candidates:
        if i < occupied:
            continue
        low, high = lo[i:i+6], hi[i:i+6]
        a, b = low.min(axis=0), high.max(axis=0)
        if (a >= b).any():
            continue
        if not (((low == a) | (low == b)).all() and ((high == a) | (high == b)).all()):
            continue
        axes = flat[i:i+6].argmax(axis=1)
        planes = low[np.arange(6), axes]
        sides = (planes == b[axes]).astype(np.int32)
        if len(set(2 * axes + sides)) != 6:
            continue
        occupied = i + 6
        yield a, b, axes, sides, int(quads[i])


def hidden_faces(mesh):
    """Só retira uma face se um sólido adjacente cobrir toda a sua face externa."""
    boxes = list(closed_boxes(mesh))
    if len(boxes) < 2:
        return set()
    starts = np.asarray([box[0] for box in boxes])
    ends = np.asarray([box[1] for box in boxes])
    hidden = set()
    for a, b, axes, sides, first in boxes:
        # Cada candidato deve cobrir toda a faixa nos dois eixos transversais.
        covers = (starts <= a) & (ends >= b)
        for axis in range(3):
            mask = covers[:, (axis + 1) % 3] & covers[:, (axis + 2) % 3]
            if not mask.any():
                continue
            left, right = starts[mask, axis], ends[mask, axis]
            negative = ((left < a[axis]) & (right >= a[axis])).any()
            positive = ((left <= b[axis]) & (right > b[axis])).any()
            for offset in np.flatnonzero(axes == axis):
                if (positive if sides[offset] else negative):
                    hidden.add(first + int(offset))
    return hidden


def encode_glass(mesh):
    """VidroSolana, inteiro por face. UV3 viaja no FBX sem ocupar Tinta.a."""
    attr = mesh.attributes.get("VidroSolana")
    if attr is None:
        return
    if attr.domain != "FACE" or attr.data_type != "INT":
        raise ValueError(f"{mesh.name}: VidroSolana deve ser INT em FACE")
    values = [item.value for item in attr.data]
    if any(abs(v) > 4 and v != 5 for v in values):
        raise ValueError(f"{mesh.name}: perfil VidroSolana inválido")
    layers = mesh.uv_layers
    if len(layers) >= 3 and layers[2].name != "VidroSolanaUV":
        raise ValueError(f"{mesh.name}: UV3 já está em uso")
    while len(layers) < 3:
        layers.new(name="VidroSolanaUV" if len(layers) == 2 else "UVReserva", do_init=False)
    channel = layers[2].data
    for face, profile in zip(mesh.polygons, values):
        for loop in face.loop_indices:
            channel[loop].uv = (profile, 17.0)


def export(target):
    if not bpy.app.background or Path(bpy.data.filepath).name != "Solana.blend":
        raise RuntimeError("Use o Blender em background com Solana.blend.")
    removed = 0
    for obj in bpy.context.scene.objects:
        if obj.type != "MESH" or obj.name.startswith(("COL ", "Guia ")):
            continue
        mesh = obj.data
        encode_glass(mesh)
        hidden = hidden_faces(mesh)
        if not hidden:
            continue
        before = len(mesh.polygons)
        bm = bmesh.new()
        try:
            bm.from_mesh(mesh)
            bm.faces.ensure_lookup_table()
            bmesh.ops.delete(bm, geom=[bm.faces[i] for i in hidden], context="FACES")
            bm.to_mesh(mesh)
        finally:
            bm.free()
        mesh.update()
        if before - len(mesh.polygons) != len(hidden) or "Tinta" not in mesh.color_attributes:
            raise RuntimeError(obj.name)
        removed += len(hidden)
    print(f"Solana | {removed} faces internas retiradas na exportação")
    bpy.ops.export_scene.fbx(filepath=str(target), apply_scale_options="FBX_SCALE_UNITS",
                             use_mesh_modifiers=True, bake_anim=False, colors_type="SRGB",
                             axis_forward="-Z", axis_up="Y")


if __name__ == "__main__":
    export(Path(sys.argv[sys.argv.index("--") + 1]) if "--" in sys.argv else DEFAULT)
