using UnityEngine;

public abstract class PuzzleInteractable : MonoBehaviour
{
    public virtual bool CanInteract()
    {
        return true;
    }

    public abstract void Interact();
}