
using UnityEngine;

public class IgnitableObject : MonoBehaviour
{
    [Header("Ignition Settings")]
    [SerializeField] private Light objectLight;
    [SerializeField] private bool canExtinguish = false;

    [Header("Visual Settings")]
    [SerializeField] private GameObject unlitVisual;
    [SerializeField] private GameObject litVisual;

    [Header("Timed Flame Settings")]
    [SerializeField] private bool useTimedFlame = false;
    [SerializeField] private float burnDuration = 20f;

    private bool isLit;
    private float remainingBurnTime;

    public bool IsLit => isLit;
    public bool CanExtinguish => canExtinguish;

    private void Awake()
    {
        isLit = false;

        if (objectLight != null)
            objectLight.enabled = false;

        UpdateVisuals();
    }

    private void Update()
    {
        if (!isLit || !useTimedFlame)
            return;

        remainingBurnTime -= Time.deltaTime;

        if (remainingBurnTime <= 0f)
        {
            TurnOffFlame();
            Debug.Log(gameObject.name + " has burned out!");
        }
    }

    public void Ignite()
    {
        if (isLit)
            return;

        isLit = true;
        remainingBurnTime = burnDuration;

        if (objectLight != null)
            objectLight.enabled = true;

        UpdateVisuals();

        Debug.Log(gameObject.name + " has been ignited!");
    }

    public void Extinguish()
    {
        if (!isLit || !canExtinguish)
            return;

        TurnOffFlame();

        Debug.Log(gameObject.name + " has been extinguished!");
    }

    private void TurnOffFlame()
    {
        isLit = false;
        remainingBurnTime = 0f;

        if (objectLight != null)
            objectLight.enabled = false;

        UpdateVisuals();
    }

    private void UpdateVisuals()
    {
        if (unlitVisual != null)
            unlitVisual.SetActive(!isLit);

        if (litVisual != null)
            litVisual.SetActive(isLit);
    }
}
