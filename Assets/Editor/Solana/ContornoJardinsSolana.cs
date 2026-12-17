using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.AssetImporters;
using UnityEngine;

// Somente física estática. A lista usa as chaves locais de PecasSolana,
// independentes de onde cada instância foi colocada no distrito.
[ScriptedImporter(1, "solanabordas")]
public sealed class ContornoJardinsSolana : ScriptedImporter
{
    const float Epsilon = 0.00025f;

    public override void OnImportAsset(AssetImportContext ctx)
    {
        string[] lines = File.ReadAllLines(ctx.assetPath);
        string source = lines[0].Trim();
        ctx.DependsOnArtifact(source);
        var pieces = AssetDatabase.LoadAllAssetsAtPath(source).OfType<Mesh>()
            .Where(m => m.name.EndsWith(" · 2", StringComparison.Ordinal))
            .ToDictionary(m => m.name, StringComparer.Ordinal);

        var root = new TextAsset(source) { name = "Contornos físicos dos jardins" };
        ctx.AddObjectToAsset("origem", root);
        ctx.SetMainObject(root);
        foreach (string key in lines.Skip(1).Where(x => !string.IsNullOrWhiteSpace(x)))
        {
            if (!pieces.TryGetValue(key + " · 2", out var mesh))
                throw new InvalidDataException("Canteiro ausente em " + source + " — " + key);

            ctx.AddObjectToAsset(key, Build(mesh));
        }
    }

    static Mesh Build(Mesh source)
    {
        var vertices = source.vertices;
        var triangles = source.triangles;
        var levels = new List<float>();
        foreach (float y in vertices.Select(p => p.y).OrderBy(y => y))
            if (levels.Count == 0 || y - levels[levels.Count - 1] > Epsilon)
                levels.Add(y);

        // Jardim aberto ou canteiro com terra elevada. Os dois perfis
        // compartilham o tampo e os chanfros de 21 e 16 mm.
        float top = levels.Last();
        bool hasFloor = levels.Count == 7;
        if ((!hasFloor && levels.Count != 6) || Mathf.Abs(top - levels[0] - .68f) > Epsilon ||
            Mathf.Abs(top - levels[levels.Count - 2] - .016f) > Epsilon ||
            Mathf.Abs(top - levels[levels.Count - 3] - .021f) > Epsilon ||
            (hasFloor && Mathf.Abs(top - levels[3] - .059f) > Epsilon))
            throw new InvalidDataException("Revisar perfil de colisão de " + source.name);

        var positions = new List<Vector3>();
        var indices = new List<int>();
        var ids = new Dictionary<Vector3, int>();
        int Index(Vector3 p)
        {
            if (ids.TryGetValue(p, out int id)) return id;
            id = positions.Count;
            positions.Add(p);
            ids.Add(p, id);
            return id;
        }
        void Face(Vector3 a, Vector3 b, Vector3 c)
        {
            indices.Add(Index(a));
            indices.Add(Index(b));
            indices.Add(Index(c));
        }

        int outside = 0, inside = 0;
        for (int i = 0; i < triangles.Length; i += 3)
        {
            var a = vertices[triangles[i]];
            var b = vertices[triangles[i + 1]];
            var c = vertices[triangles[i + 2]];
            float low = Mathf.Min(a.y, Mathf.Min(b.y, c.y));
            float high = Mathf.Max(a.y, Mathf.Max(b.y, c.y));
            if (high - low < Epsilon)
            {
                Face(a, b, c); // Preserva os apoios e suas diagonais originais.
                continue;
            }
            if (high < top - Epsilon) continue;
            Face(a, b, c);

            // Uma parede por aresta inferior do chanfro. A ordem cíclica
            // mantém a normal de fora para fora e a de dentro para o jardim.
            if (a.y > top - Epsilon) (a, b, c) = (b, c, a);
            if (b.y > top - Epsilon) (a, b, c) = (c, a, b);
            if (a.y > top - Epsilon || b.y > top - Epsilon) continue;
            bool inner = Mathf.Abs(low - levels[levels.Count - 2]) < Epsilon;
            if (inner) inside++;
            else outside++;
            float bottom = inner && hasFloor ? levels[3] : levels[0];
            var footA = new Vector3(a.x, bottom, a.z);
            var footB = new Vector3(b.x, bottom, b.z);
            Face(footA, footB, b);
            Face(footA, b, a);
        }
        if (inside == 0 || inside != outside || indices.Count >= triangles.Length)
            throw new InvalidDataException("Bordas incompletas em " + source.name);

        var result = new Mesh { name = "Colisão · " + source.name };
        result.SetVertices(positions);
        result.SetTriangles(indices, 0);
        return result;
    }
}
