using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ButtonHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    [SerializeField] float hoverScale = 1.08f;
    [SerializeField] float pressScale = 0.95f;
    [SerializeField] float speed = 14f;

    Selectable selectable;
    Vector3 baseScale;
    float target = 1f;
    bool hovered;

    void Awake()
    {
        selectable = GetComponent<Selectable>();
        baseScale = transform.localScale;
    }

    void OnDisable()
    {
        hovered = false;
        target = 1f;
        transform.localScale = baseScale;
    }

    void Update()
    {
        float goal = Interactable ? target : 1f;
        float blend = 1f - Mathf.Exp(-speed * Time.unscaledDeltaTime);
        transform.localScale = Vector3.Lerp(transform.localScale, baseScale * goal, blend);
    }

    bool Interactable => selectable == null || selectable.IsInteractable();

    public void OnPointerEnter(PointerEventData _)
    {
        hovered = true;
        target = hoverScale;
    }

    public void OnPointerExit(PointerEventData _)
    {
        hovered = false;
        target = 1f;
    }

    public void OnPointerDown(PointerEventData _) => target = pressScale;
    public void OnPointerUp(PointerEventData _) => target = hovered ? hoverScale : 1f;
}
