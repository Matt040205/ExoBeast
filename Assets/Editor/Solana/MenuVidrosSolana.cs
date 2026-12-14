using ExoBeasts.Solana;
using UnityEditor;

internal static class MenuVidrosSolana
{
    const string Pasta="Tools/ExoBeast/Solana/Vidros/";
    const string Efeito=Pasta+"Reflexos ativos";
    const string Mapa=Pasta+"Mostrar superfícies";

    const string Cobertura=Pasta+"Mostrar fontes do reflexo";

    [MenuItem(Cobertura)]
    static void Fontes()
    {
        ReflexosSolana.MostrarFontes=!ReflexosSolana.MostrarFontes;
        ReflexosSolana.Diagnostico=false;
        SceneView.RepaintAll();
    }

    [MenuItem(Cobertura,true)]
    static bool VerificarFontes()
    {
        Menu.SetChecked(Cobertura,ReflexosSolana.MostrarFontes);
        return ReflexosSolana.Ativos;
    }

    [MenuItem(Efeito)]
    static void Ativar()
    {
        ReflexosSolana.Ativos=!ReflexosSolana.Ativos;
        SceneView.RepaintAll();
    }

    [MenuItem(Efeito,true)]
    static bool Estado()
    {
        Menu.SetChecked(Efeito,ReflexosSolana.Ativos);
        return true;
    }

    [MenuItem(Mapa)]
    static void Diagnostico()
    {
        ReflexosSolana.MostrarFontes=false;
        ReflexosSolana.Diagnostico=!ReflexosSolana.Diagnostico;
        SceneView.RepaintAll();
    }

    [MenuItem(Mapa,true)]
    static bool Verificar()
    {
        Menu.SetChecked(Mapa,ReflexosSolana.Diagnostico);
        return ReflexosSolana.Ativos;
    }
}
