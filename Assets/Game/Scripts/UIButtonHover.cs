using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class UIButtonHover : MonoBehaviour,
    IPointerEnterHandler,
    IPointerExitHandler,
    IPointerDownHandler,
    IPointerUpHandler,
    ISelectHandler,
    IDeselectHandler
{
    [Header("Scale Settings")]
    [SerializeField] private float hoverScale = 1.05f;
    [SerializeField] private float pressedScale = 0.97f;
    [SerializeField] private float animationSpeed = 15f;

    private Vector3 originalScale;
    private Button button;

    private bool isHovered;
    private bool isSelected;
    private bool isPressed;

    private void Awake()
    {
        originalScale = transform.localScale;
        button = GetComponent<Button>();
    }

    private void OnEnable()
    {
        isHovered = false;
        isSelected = EventSystem.current != null &&
            EventSystem.current.currentSelectedGameObject == gameObject;
        isPressed = false;

        transform.localScale = originalScale;
    }

    private void Update()
    {
        float targetScale = 1f;

        if (button != null && button.interactable)
        {
            if (isPressed)
            {
                targetScale = pressedScale;
            }
            else if (isHovered || isSelected)
            {
                targetScale = hoverScale;
            }
        }

        transform.localScale = Vector3.Lerp(
            transform.localScale,
            originalScale * targetScale,
            1f - Mathf.Exp(
                -animationSpeed * Time.unscaledDeltaTime
            )
        );
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        isHovered = true;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        isHovered = false;
        isPressed = false;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        isPressed = true;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        isPressed = false;
    }

    public void OnSelect(BaseEventData eventData)
    {
        isSelected = true;
    }

    public void OnDeselect(BaseEventData eventData)
    {
        isSelected = false;
        isPressed = false;
    }

    private void OnDisable()
    {
        transform.localScale = originalScale;
    }
}