using UnityEditor;
using UnityEngine;
using System.IO;

public class BuildScript
{
    [MenuItem("Build/Export Android")]
    public static void ExportAndroid()
    {
        string exportPath = "../../../android/unityLibrary";

        // Ensure directory exists
        Directory.CreateDirectory(exportPath);

        // Configure build options - export as project
        BuildPlayerOptions buildOptions = new BuildPlayerOptions();
        buildOptions.scenes = new[] { "Assets/Scenes/SampleScene.unity" };
        buildOptions.locationPathName = exportPath;
        buildOptions.target = BuildTarget.Android;
        buildOptions.options = BuildOptions.None;

        // Build
        BuildPipeline.BuildPlayer(buildOptions);
        Debug.Log("Android export completed to: " + exportPath);
    }

    [MenuItem("Build/Export iOS")]
    public static void ExportIOS()
    {
        string exportPath = "../../../ios/UnityLibrary";

        Directory.CreateDirectory(exportPath);

        BuildPlayerOptions buildOptions = new BuildPlayerOptions();
        buildOptions.scenes = new[] { "Assets/Scenes/SampleScene.unity" };
        buildOptions.locationPathName = exportPath;
        buildOptions.target = BuildTarget.iOS;
        buildOptions.options = BuildOptions.None;

        BuildPipeline.BuildPlayer(buildOptions);
        Debug.Log("iOS export completed to: " + exportPath);
    }
}
