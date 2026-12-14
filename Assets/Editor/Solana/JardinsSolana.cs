using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

// Dados de importação. A planta é a referência comum entre o modelo, o
// plantio e a forração. O Transform de uma instância nunca entra na chave.
[Serializable]
internal sealed class JardinsSolana
{
    internal const string Planta="Assets/Mapas/Solana/Coqueiros.solanapalmas";
    internal const string Local="Forração/";
    [Serializable]
    internal sealed class Area
    {
        public string tipo;
        public Vector3 pivo;
        public Rect limites;
        public Vector2[] contorno;

        internal string Chave => FormattableString.Invariant($"{pivo.x:0.###} {pivo.y:0.###} {pivo.z:0.###}");

        internal bool Contem(Vector2 p)
        {
            if(!limites.Contains(p))return false;
            if(contorno==null || contorno.Length==0)return true;
            bool dentro=false;
            var a=contorno[contorno.Length-1];
            foreach(var b in contorno)
            {
                if((a.y>p.y)!=(b.y>p.y) && p.x<a.x+(p.y-a.y)*(b.x-a.x)/(b.y-a.y))
                    dentro=!dentro;
                a=b;
            }
            return dentro;
        }
    }

    public List<Area> areas=new List<Area>();
    internal Area Buscar(string tipo,Vector3 p)
    {
        var ponto=new Vector2(p.x,p.z);
        foreach(var a in areas)if(a.tipo==tipo && a.Contem(ponto))return a;
        return null;
    }

    internal void Adicionar(string tipo,Vector3 pivo,Rect limites,Vector2[] contorno=null)
    {
        areas.Add(new Area{tipo=tipo,pivo=pivo,limites=limites,contorno=contorno});
    }

    internal static JardinsSolana Ler()
    {
        var dados=AssetDatabase.LoadAssetAtPath<TextAsset>(Planta);
        if(!dados)throw new InvalidDataException("Faltam os contornos dos jardins em "+Planta);
        return JsonUtility.FromJson<JardinsSolana>(dados.text);
    }
}
