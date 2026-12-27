// Project Owner & Creator: Muhamed Alzarqi
// AI Programming Assistant: Claude (Anthropic)
// Created through human-AI collaboration
using System;
using System.IO;
using Ballance2.Editor.Modding;
using Ballance2.Editor.Modding.LevelMaker;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace Ballance2.Editor
{
  public static class CIBuild
  {
    private const string Root = "Assets/StreamingAssets/BuiltInPackages";

    public static void Build()
    {
      var target = BuildTarget.Android;
      var args = Environment.GetCommandLineArgs();
      var i = Array.IndexOf(args, "-customBuildPath");
      var output = i >= 0 ? args[i + 1] : "build/Android/Ballance.apk";

      Pack(target, "Assets/Game/PackageDef.xml", "core", Root + "/Core");
      foreach (var name in new[] { "core.assets.skys", "core.sounds", "core.sounds.music" })
        Pack(target, "Assets/Packages/" + name + "/PackageDef.xml", name, Root + "/Packages");

      for (var n = 1; n <= 13; n++)
      {
        var json = AssetDatabase.LoadAssetAtPath<TextAsset>($"Assets/Game/Levels/Level{n:00}/Level.json");
        var name = $"level{n:00}";
        var error = LevelPacker.DoPackPackage(target, json, name, Root + "/Levels");
        Check(error, Root + "/Levels/" + name + ".ballance");
      }
      AssetDatabase.Refresh();

      // Separate id, so it installs next to the original APK
      PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, "com.muhamedalzarqi.ballance");

      var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
      {
        scenes = new[] { "Assets/Scenes/Main.unity" },
        locationPathName = output,
        target = target,
      });
      if (report.summary.result != BuildResult.Succeeded)
        EditorApplication.Exit(1);
    }

    private static void Pack(BuildTarget target, string def, string name, string dir)
    {
      Directory.CreateDirectory(dir);
      var error = PackagePacker.DoPackPackage(target, AssetDatabase.LoadAssetAtPath<TextAsset>(def), name, dir);
      Check(error, dir + "/" + name + ".ballance");
    }

    private static void Check(string error, string file)
    {
      if (!string.IsNullOrEmpty(error) || !File.Exists(file))
        throw new Exception("Packing failed: " + file + " " + error);
    }
  }
}
