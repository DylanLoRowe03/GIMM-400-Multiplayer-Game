using UnityEngine;

public class ExitDoor : MonoBehaviour
{
    [Header("Unlock Requirement")]
    [SerializeField] private VampireEncounter vampireEncounter;

    [Header("Door Visuals")]
    [SerializeField] private GameObject closedDoorVisual;
    [SerializeField] private GameObject openedDoorVisual;

    [Header("Collision")]
    [SerializeField] private Collider doorCollider;

    public bool IsUnlocked { get; private set; }

    private void Start()
    {
        if (closedDoorVisual != null)
            closedDoorVisual.SetActive(true);

        if (openedDoorVisual != null)
            openedDoorVisual.SetActive(false);

        if (doorCollider != null)
            doorCollider.enabled = true;
    }

    private void Update()
    {
        if (!IsUnlocked &&
            vampireEncounter != null &&
            vampireEncounter.IsCompleted)
        {
            UnlockDoor();
        }
    }

    public void UnlockDoor()
    {
        if (IsUnlocked)
            return;

        IsUnlocked = true;

        if (closedDoorVisual != null)
            closedDoorVisual.SetActive(false);

        if (openedDoorVisual != null)
            openedDoorVisual.SetActive(true);

        if (doorCollider != null)
            doorCollider.enabled = false;

        Debug.Log("Exit door unlocked!");
    }
}