
using UnityEngine;

public class LaserMenuAnimation : MonoBehaviour
{
    [Header("Animation Settings")]
    [SerializeField] private float rotationSpeed = 20f;
    [SerializeField] private float pulseSpeed = 2f;
    [SerializeField] private float pulseAmount = 0.08f;

    private Vector3 originalScale;

    private void Start()
    {
        originalScale = transform.localScale;
    }

    private void Update()
    {
        AnimatePulse();
    }

    private void AnimatePulse()
    {
        float pulse = 1f +
            Mathf.Sin(Time.time * pulseSpeed) * pulseAmount;

        transform.localScale = originalScale * pulse;
    }

    public void RotateLaserObject()
    {
        transform.Rotate(
            Vector3.forward * rotationSpeed * Time.deltaTime
        );
    }
}
