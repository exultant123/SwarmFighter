using UnityEngine;

public class MenuPulse : MonoBehaviour
{
    [SerializeField] float scaleAmount = 0.03f;
    [SerializeField] float floatAmount = 8f;
    [SerializeField] float speed = 1.6f;

    RectTransform rect;
    Vector3 baseScale;
    Vector2 basePosition;

    void Awake()
    {
        rect = transform as RectTransform;
        baseScale = transform.localScale;
        if (rect != null) basePosition = rect.anchoredPosition;
    }

    void Update()
    {
        float wave = Mathf.Sin(Time.unscaledTime * speed);
        transform.localScale = baseScale * (1f + wave * scaleAmount);
        if (rect != null) rect.anchoredPosition = basePosition + Vector2.up * (wave * floatAmount);
    }
}
