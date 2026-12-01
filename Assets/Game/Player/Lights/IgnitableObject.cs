using UnityEngine;

public class IgnitableObject : MonoBehaviour
{
    [Header("Ignition Settings")]
    [SerializeField] private Light objectLight;
    [SerializeField] private bool canExtinguish = false;

    private bool isLit;

    public bool IsLit => isLit;
    public bool CanExtinguish => canExtinguish;

    private void Awake()
    {
        isLit = false;

        if (objectLight != null)
        {
            objectLight.enabled = false;
        }
    }

    public void Ignite()
    {
        if (isLit)
            return;

        isLit = true;

        if (objectLight != null)
        {
            objectLight.enabled = true;
        }

        Debug.Log(gameObject.name + " has been ignited!");
    }

    public void Extinguish()
    {
        if (!isLit || !canExtinguish)
            return;

        isLit = false;

        if (objectLight != null)
        {
            objectLight.enabled = false;
        }

        Debug.Log(gameObject.name + " has been extinguished!");
    }
}