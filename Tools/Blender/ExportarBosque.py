"""Extrai a implantação do parque do Solana.blend sem alterar o modelo-base.

blender -b Tools/Blender/Solana.blend --python-exit-code 1 --python Tools/Blender/ExportarBosque.py
O argumento opcional após -- indica um destino alternativo.
"""
import math
import random
import sys
from collections import Counter
from pathlib import Path

import bpy
from mathutils import Vector

DEST = Path(__file__).resolve().parents[2] / "Assets/Mapas/Solana/Bosque.solanacopas"


def layout():
    # O modelo de referência repete seis quads de tronco e três copas por árvore.
    for obj in sorted(bpy.context.scene.objects, key=lambda o: o.name):
        if not obj.name.startswith("16 Parque "):
            continue
        v = obj.data.vertices
        if len(v) % 226 or len(v) // 226 * 65 != len(obj.data.polygons):
            raise ValueError(f"Topologia inesperada em {obj.name}")
        for i in range(0, len(v), 226):
            points = [obj.matrix_world @ v[k].co for k in range(i, i + 226)]
            feet = points[:24:4]
            if max(p.z for p in feet) - min(p.z for p in feet) > .01:
                raise ValueError(f"Base inclinada em {obj.name}, vértice {i}")
            center = sum(feet, Vector()) / 6
            x, y, z = -center.x, center.z + .48, -center.y
            # Duas bases ficaram na linha d'água após a abertura da enseada norte.
            if y < 12.2 or math.hypot(x + 21.69, z - 77.83) < .2:
                continue
            ht = max(p.z for p in points) - y
            yield obj.name[-5:], x, y, z, ht


def road(x, z):
    # Distância ao eixo mais próximo na parte arborizada das duas rotas.
    def segment(a, b, p, lo, hi):
        return math.hypot(a - p, b - min(hi, max(lo, b)))

    return min(segment(z, x, 33, -117, -50), segment(x, z, -49.7, 9, 33),
               segment(z, x, 9.4, -50, 0), segment(x, z, -59, -108, -48),
               segment(z, x, -48, -59, -21), segment(x, z, -21, -48, 33))


def export(path):
    rng = random.Random(23876)
    # Acentos violetas nos acessos, na curva e no limite arborizado da margem.
    groups = [(-102, 49), (-63, -87), (-40, -70), (-15, 55), (-68, 12), (-38, -32)]
    planted = []
    species = Counter()
    rows = []
    for sector, x, y, z, size in sorted(layout(), key=lambda t: -t[4]):
        if any((x - a)**2 + (z - b)**2 < 2.8**2 for a, b in planted):
            continue
        d = road(x, z)
        if d < 7.35:
            continue
        edge = d < 17 or x > -29 or y < 19.5
        purple = min(math.hypot(x - a, z - b) for a, b in groups)
        if purple < 10 and rng.random() < .68 and y > 18:
            kind = "C"
        elif rng.random() < (.72 if edge else .13):
            kind = "A"
        else:
            kind = "B"
        planted.append((x, z))
        species[kind] += 1
        h = max(5., size * dict(A=.94, B=.86, C=.82)[kind])
        radius = min(h * dict(A=.325, B=.445, C=.435)[kind] * rng.uniform(.87, 1.12),
                     d - 4.4, 5.65)
        rows.append(f"{sector} {kind} {x:.3f} {y:.3f} {z:.3f} {h:.3f} {radius:.3f} {rng.randrange(1, 2**30)}")
    if len(set(row[:5] for row in rows)) != 15:
        raise ValueError("Setores incompletos")
    header = "# setor tipo x y z altura raio semente\n"
    path.write_bytes((header + "\n".join(sorted(rows)) + "\n").encode())
    print("Bosque", len(planted), species)


if __name__ == "__main__":
    export(Path(sys.argv[sys.argv.index("--") + 1]) if "--" in sys.argv else DEST)
