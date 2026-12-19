using UnityEngine;
using UnityEditor;
using UnityEditor.Build.Reporting;
using System.IO;
using ExoBeast.CharacterNPR.Editor;
public static class PlayerLabBuild
{
    public static void Build()
    {
        AyameMaps.RegenerateStars();
        PlayerSettings.companyName="AyamePilotLab";
        PlayerSettings.productName="NPR06pProbe";
        PlayerSettings.runInBackground=true;
        PlayerSettings.colorSpace=ColorSpace.Gamma;
        PlayerSettings.enableFrameTimingStats=true;
        PlayerSettings.fullScreenMode=FullScreenMode.Windowed;
        PlayerSettings.defaultScreenWidth=1920;
        PlayerSettings.defaultScreenHeight=1080;
        Directory.CreateDirectory("Build");
        var result=BuildPipeline.BuildPlayer(new[]{AyamePilot.PathScene},"Build/Ayame.exe",BuildTarget.StandaloneWindows64,BuildOptions.Development);
        if (result.summary.result!=BuildResult.Succeeded)throw new System.Exception("Build "+result.summary.result);
        Debug.Log("NPR | Player "+result.summary.result);
    }
}
