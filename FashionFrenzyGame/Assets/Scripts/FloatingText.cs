using UnityEngine;
using TMPro;

// Put this on the FloatingText prefab. It rises and fades, then removes itself.
public class FloatingText : MonoBehaviour
{
    public float riseSpeed = 120f;   // how fast it rises
    public float lifetime = 1.5f;    // seconds before it disappears

    private TMP_Text text;
    private RectTransform rect;
    private float timer;

    void Awake()
    {
        text = GetComponent<TMP_Text>();
        rect = GetComponent<RectTransform>();
    }

    void Update()
    {
        timer += Time.deltaTime;

        // Rise
        rect.anchoredPosition += Vector2.up * riseSpeed * Time.deltaTime;

        // Fade out
        Color color = text.color;
        color.a = 1f - (timer / lifetime);
        text.color = color;

        if (timer >= lifetime)
        {
            Destroy(gameObject);
        }
    }
}
