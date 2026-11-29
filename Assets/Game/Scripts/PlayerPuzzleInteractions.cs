using UnityEngine;

public class PlayerPuzzleInteraction : MonoBehaviour
{
    [Header("Interaction Settings")]
    [SerializeField] private float interactionRange = 2f;

    public bool TryInteract()
    {
        PuzzleInteractable[] interactables =
            FindObjectsByType<PuzzleInteractable>(
                FindObjectsSortMode.None);

        PuzzleInteractable closest = null;
        float closestDistance = interactionRange;

        foreach (PuzzleInteractable interactable in interactables)
        {
            if (!interactable.isActiveAndEnabled ||
                !interactable.CanInteract())
            {
                continue;
            }

            float distance = Vector3.Distance(
                transform.position,
                interactable.transform.position);

            if (distance < closestDistance)
            {
                closest = interactable;
                closestDistance = distance;
            }
        }

        if (closest == null)
            return false;

        closest.Interact();

        return true;
    }
}