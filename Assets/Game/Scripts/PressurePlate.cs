
using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class PressurePlate : MonoBehaviour
{
    [Header("Original Visuals")]
    [SerializeField] private Renderer plateRenderer;
    [SerializeField] private Color inactiveColor = Color.gray;
    [SerializeField] private Color activeColor = Color.green;

    [Header("Sprite Visuals")]
    [SerializeField] private SpriteRenderer plateSpriteRenderer;
    [SerializeField] private Color inactiveSpriteColor = Color.white;
    [SerializeField] private Color activeSpriteColor = Color.green;

    private BoxCollider plateCollider;

    public bool IsActivated { get; private set; }

    private void Awake()
    {
        plateCollider = GetComponent<BoxCollider>();
    }

    private void Start()
    {
        UpdateVisuals();
    }

    private void FixedUpdate()
    {
        bool crateDetected = false;

        Vector3 center = transform.TransformPoint(
            plateCollider.center
        );

        Vector3 halfExtents = Vector3.Scale(
            plateCollider.size * 0.5f,
            transform.lossyScale
        );

        Collider[] hits = Physics.OverlapBox(
            center,
            halfExtents,
            transform.rotation
        );

        foreach (Collider hit in hits)
        {
            HeavyCarryable crate =
                hit.GetComponentInParent<HeavyCarryable>();

            if (crate == null || crate.IsCarried)
                continue;

            Vector3 localPosition =
                transform.InverseTransformPoint(
                    crate.transform.position
                ) - plateCollider.center;

            if (Mathf.Abs(localPosition.x) >
                plateCollider.size.x * 0.5f)
                continue;

            if (Mathf.Abs(localPosition.z) >
                plateCollider.size.z * 0.5f)
                continue;

            crateDetected = true;
            break;
        }

        if (IsActivated != crateDetected)
        {
            IsActivated = crateDetected;

            UpdateVisuals();

            Debug.Log(
                gameObject.name +
                (IsActivated ? " activated!" : " deactivated!")
            );
        }
    }

    private void UpdateVisuals()
    {
        if (plateSpriteRenderer != null)
        {
            plateSpriteRenderer.color =
                IsActivated
                ? activeSpriteColor
                : inactiveSpriteColor;
        }
        else if (plateRenderer != null)
        {
            plateRenderer.material.color =
                IsActivated
                ? activeColor
                : inactiveColor;
        }
    }
}
