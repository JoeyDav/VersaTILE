using UnityEngine;

public class ObstacleAnimator : MonoBehaviour
{
    [SerializeField] private Sprite[] frames;
    [SerializeField] private float minInterval = 0.08f;
    [SerializeField] private float maxInterval = 0.25f;

    private SpriteRenderer sr;
    private float timer;
    private float currentInterval;
    private int index;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        currentInterval = Random.Range(minInterval, maxInterval);
    }

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= currentInterval)
        {
            timer -= currentInterval;
            index = (index + 1) % frames.Length;
            sr.sprite = frames[index];
            currentInterval = Random.Range(minInterval, maxInterval);
        }
    }
}
