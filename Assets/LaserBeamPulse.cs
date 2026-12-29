
using UnityEngine;
using UnityEngine.UI;

public class LaserBeamPulse : MonoBehaviour
{
    public Image laserImage;
    public float pulseSpeed = 3f;
    public float minimumAlpha = 0.35f;

    private Color originalColor;

    void Start()
    {
        if (laserImage == null)
        {
            laserImage = GetComponent<Image>();
        }

        if (laserImage != null)
        {
            originalColor = laserImage.color;
        }
    }

    void Update()
    {
        if (laserImage == null) return;

        float pulse = (Mathf.Sin(Time.time * pulseSpeed) + 1f) / 2f;
        float alpha = Mathf.Lerp(minimumAlpha, 1f, pulse);

        Color newColor = originalColor;
        newColor.a = alpha;
        laserImage.color = newColor;
    }
}
