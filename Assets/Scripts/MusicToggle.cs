
using UnityEngine;
using TMPro;

public class MusicToggle : MonoBehaviour
{
    public AudioSource backgroundMusic;
    public TMP_Text buttonText;

    public void ToggleMusic()
    {
        if (backgroundMusic == null) return;

        backgroundMusic.mute = !backgroundMusic.mute;

        if (buttonText != null)
        {
            buttonText.text = backgroundMusic.mute ? "OFF" : "ON";
        }
    }
}
