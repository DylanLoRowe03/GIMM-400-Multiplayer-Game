
using UnityEngine;

[RequireComponent(typeof(IgnitableObject))]
public class BrazierVisual : MonoBehaviour
{
    [Header("Brazier Settings")]
    [SerializeField] private Light brazierLight;
    [SerializeField] private Renderer flameRenderer;

    [Header("Flame Color")]
    [SerializeField]
    private Color flameColor =
        new Color(1f, 0.5f, 0.1f);

    private IgnitableObject ignitable;

    private void Awake()
    {
        ignitable = GetComponent<IgnitableObject>();

        if (flameRenderer != null)
        {
            flameRenderer.material.color = flameColor;
        }
    }

    private void LateUpdate()
    {
        bool isLit = ignitable.IsLit;

        if (brazierLight != null)
        {
            brazierLight.enabled = isLit;
        }

        if (flameRenderer != null)
        {
            flameRenderer.enabled = isLit;
        }
    }
}
