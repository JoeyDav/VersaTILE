using System;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;
using UnityEngine;

public class PythonRunner : MonoBehaviour
{
    [Tooltip("Optional. Leave empty to auto-detect the project venv.")]
    [SerializeField] private string pythonExecutableOverride = "";

    private Process pythonProcess;

    public bool StartPython()
    {
        if (pythonProcess != null)
        {
            if (!pythonProcess.HasExited)
                return true;

            pythonProcess.Dispose();
            pythonProcess = null;
        }

        string pythonPath = PythonLocator.FindPython(pythonExecutableOverride);

        if (pythonPath == null)
        {
            UnityEngine.Debug.LogError(PythonLocator.MissingVenvMessage);
            return false;
        }

        try
        {
            ProcessStartInfo startInfo = new ProcessStartInfo
            {
                FileName = pythonPath,
                Arguments = "\"" + PythonLocator.ScriptPath + "\"",
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true
            };

            pythonProcess = new Process { StartInfo = startInfo };
            pythonProcess.Start();
            MonitorPythonProcess(pythonProcess);
            return true;
        }
        catch (Exception exception)
        {
            UnityEngine.Debug.LogWarning("Failed to start Python: " + exception.Message);
            return false;
        }
    }

    private async void MonitorPythonProcess(Process process)
    {
        try
        {
            Task<string> outputTask =
                process.StandardOutput.ReadToEndAsync();

            Task<string> errorTask =
                process.StandardError.ReadToEndAsync();

            await Task.WhenAll(outputTask, errorTask);

            string output = await outputTask;
            string errors = await errorTask;

            if (!string.IsNullOrEmpty(output))
                UnityEngine.Debug.Log("Python Output: " + output);

            if (!string.IsNullOrEmpty(errors))
                UnityEngine.Debug.LogError("Python Error: " + errors);

            if (process.ExitCode != 0)
            {
                UnityEngine.Debug.LogError(
                    "Python exited with code: " + process.ExitCode
                );
            }
        }
        catch (Exception exception)
        {
            UnityEngine.Debug.LogError(
                "Python process error: " + exception.Message
            );
        }
        finally
        {
            process.Dispose();

            if (pythonProcess == process)
                pythonProcess = null;
        }
    }

    public void StopPython()
    {
        if (pythonProcess == null)
            return;

        try
        {
            if (!pythonProcess.HasExited)
                pythonProcess.Kill();
        }
        catch (Exception exception)
        {
            UnityEngine.Debug.LogWarning(
                "Could not stop Python: " + exception.Message
            );
        }
    }
}
