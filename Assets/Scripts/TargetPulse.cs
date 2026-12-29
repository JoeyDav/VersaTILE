
using UnityEngine;
using UnityEngine.UI;

public class TargetPulse : MonoBehaviour
{
    public Image targetImage;
    public float pulseSpeed = 2f;
    public float minScale = 1f;
    public float maxScale = 1.15f;

    private Vector3 originalScale;

    void Start()
    {
        originalScale = transform.localScale;

        if (targetImage == null)
            targetImage = GetComponent<Image>();
    }

    void Update()
    {
        float pulse = (Mathf.Sin(Time.time * pulseSpeed) + 1f) / 2f;

        float scale = Mathf.Lerp(minScale, maxScale, pulse);
        transform.localScale = originalScale * scale;

        if (targetImage != null)
        {
            Color color = targetImage.color;
            color.a = Mathf.Lerp(0.7f, 1f, pulse);
            targetImage.color = color;
        }
    }
}
