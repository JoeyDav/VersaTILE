using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    // Hook this up in a Button's OnClick() and type the scene name
    // into the string field that appears.
    public void LoadScene(string sceneName)
    {
        if (!Application.CanStreamedLevelBeLoaded(sceneName))
        {
            Debug.LogError(
                $"Scene '{sceneName}' can't be loaded. Check the spelling " +
                "and make sure it is added in File > Build Profiles " +
                "(Scene List)."
            );
            return;
        }

        SceneManager.LoadScene(sceneName);
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}