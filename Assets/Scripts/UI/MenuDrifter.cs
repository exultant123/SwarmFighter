using UnityEngine;

public class MenuDrifter : MonoBehaviour
{
    [SerializeField] float minSpeed = 25f;
    [SerializeField] float maxSpeed = 70f;
    [SerializeField] float wobble = 12f;

    RectTransform rect;
    RectTransform area;
    Vector2 velocity;
    float phase;

    void Awake()
    {
        rect = (RectTransform)transform;
        area = rect.parent as RectTransform;
        velocity = Random.insideUnitCircle.normalized * Random.Range(minSpeed, maxSpeed);
        phase = Random.value * Mathf.PI * 2f;
    }

    void Update()
    {
        if (area == null) return;

        Vector2 position = rect.anchoredPosition + velocity * Time.unscaledDeltaTime;
        Vector2 limit = area.rect.size / 2f + rect.rect.size;

        if (position.x > limit.x) position.x = -limit.x;
        else if (position.x < -limit.x) position.x = limit.x;
        if (position.y > limit.y) position.y = -limit.y;
        else if (position.y < -limit.y) position.y = limit.y;

        rect.anchoredPosition = position;
        rect.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(Time.unscaledTime + phase) * wobble);
    }
}
