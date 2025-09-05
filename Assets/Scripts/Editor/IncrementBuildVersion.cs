using System.Text.RegularExpressions;
using UnityEngine;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;

public class IncrementBuildVersion : IPostprocessBuildWithReport
{
    public int callbackOrder => 0;

    public void OnPostprocessBuild(BuildReport report)
    {
        string version = PlayerSettings.bundleVersion;
        PlayerSettings.bundleVersion = IncrementVersion(version);
        AssetDatabase.SaveAssets();
    }

    string IncrementVersion(string version)
    {
        string pattern = @"^(\d+)\.(\d+)$";
        var match = Regex.Match(version, pattern);
        if (!match.Success) return "1.1";
        var major = int.Parse(match.Groups[1].Value);
        var minor = int.Parse(match.Groups[2].Value);
        string newv = $"{major}.{++minor}";
        Debug.Log($"New Version is: {newv}");
        return newv;
    }
}
