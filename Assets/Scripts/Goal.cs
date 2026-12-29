using UnityEngine;

public class Goal : MonoBehaviour
{
    public Color offColor = Color.gray;
    public Color onColor = Color.green;
    public bool antiGoal = false;

    // Tyler's goal frames: ring when off, glowing when hit (leave empty to keep the old look)
    public Sprite offSprite;
    public Sprite onSprite;

    public bool IsOn;

    private SpriteRenderer spriteRenderer;
    private bool hitThisFrame;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void Hit()
    {
        hitThisFrame = true;
    }

    void Update()
    {
        spriteRenderer.color = IsOn ? onColor : offColor;
        if (offSprite != null && onSprite != null)
            spriteRenderer.sprite = IsOn ? onSprite : offSprite;
    }

    void LateUpdate()
    {
        IsOn = antiGoal ? !hitThisFrame : hitThisFrame;   // CHANGED
        hitThisFrame = false;
    }
}