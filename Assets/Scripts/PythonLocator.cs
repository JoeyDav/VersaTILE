using System.IO;
using UnityEngine;

public static class PythonLocator
{
    private const string ScriptsFolder = "Scripts";
    private const string ScriptName = "tile_detection.py";

    public static string ScriptPath =>
        Path.Combine(Application.dataPath, ScriptsFolder, ScriptName);

    /// <summary>
    /// Returns the path to the project venv's Python, or null if none
    /// is found. An explicit override takes priority when provided.
    /// </summary>
    public static string FindPython(string overridePath = null)
    {
        if (!string.IsNullOrWhiteSpace(overridePath))
        {
            if (File.Exists(overridePath))
                return overridePath;

            Debug.LogError("Python override path does not exist: " + overridePath);
            return null;
        }

        string scriptsDir = Path.Combine(Application.dataPath, ScriptsFolder);

        string[] candidates =
        {
            Path.Combine(scriptsDir, ".venv", "Scripts", "python.exe"), // Windows
            Path.Combine(scriptsDir, ".venv", "bin", "python3"),        // macOS/Linux
            Path.Combine(scriptsDir, ".venv", "bin", "python"),
        };

        foreach (string candidate in candidates)
        {
            if (File.Exists(candidate))
                return candidate;
        }

        return null;
    }

    public const string MissingVenvMessage =
        "Python virtual environment not found. Create it once from " +
        "Assets/Scripts:\n" +
        "  python -m venv .venv\n" +
        "  .venv\\Scripts\\pip install -r requirements.txt\n" +
        "(macOS/Linux: .venv/bin/pip install -r requirements.txt)";
}