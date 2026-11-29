using UnityEngine;

public class CombinationSymbol : PuzzleInteractable
{
    [SerializeField] private CombinationLock combinationLock;

    [SerializeField] private int symbolIndex;

    public override bool CanInteract()
    {
        return combinationLock != null &&
               combinationLock.CanInteract;
    }

    public override void Interact()
    {
        combinationLock.CycleSymbol(symbolIndex);
    }
}