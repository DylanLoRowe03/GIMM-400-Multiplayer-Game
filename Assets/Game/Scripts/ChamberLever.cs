using UnityEngine;

public class ChamberLever : PuzzleInteractable
{
    [Header("Synchronization")]
    [SerializeField] private ChamberLeverController leverController;

    [Header("Reveal Requirements")]
    [SerializeField] private FlashRevealObject flashReveal;
    [SerializeField] private FlashRevealObject[] requiredReveals;
    [SerializeField] private UVRevealObject uvClue;

    [Header("Pressure Plate Requirements")]
    [SerializeField] private PressurePlate[] pressurePlates;
    [SerializeField] private bool[] correctPlateStates;

    [Header("Brazier Requirements")]
    [SerializeField] private IgnitableObject[] requiredBraziers;

    [Header("Visuals")]
    [SerializeField] private Renderer leverRenderer;
    [SerializeField] private Color inactiveColor = Color.red;
    [SerializeField] private Color readyColor = Color.yellow;
    [SerializeField] private Color activeColor = Color.green;

    [Header("Sprite Visuals")]
    [SerializeField] private SpriteRenderer leverSpriteRenderer;
    [SerializeField] private Sprite lockedSprite;
    [SerializeField] private Sprite unlockedSprite;

    private bool permanentlyCompleted;

    public bool IsActivated { get; private set; }

    private void Update()
    {
        UpdateVisuals();
    }

    public override bool CanInteract()
    {
        if (IsActivated || permanentlyCompleted)
            return false;

        if (leverController == null)
            return false;

        return leverController.CanActivate();
    }

    public override void Interact()
    {
        if (!CanInteract())
            return;

        IsActivated = true;

        UpdateVisuals();

        Debug.Log(gameObject.name + " activated!");

        leverController.NotifyLeverActivated();
    }

    public void ResetLever()
    {
        if (permanentlyCompleted)
            return;

        IsActivated = false;
        UpdateVisuals();
    }

    public void CompleteLever()
    {
        permanentlyCompleted = true;
        IsActivated = true;

        UpdateVisuals();
    }

    public bool RequirementsMet()
    {
        return CheckReveals() &&
               CheckPressurePlates() &&
               CheckBraziers();
    }

    private bool CheckReveals()
    {
        if (flashReveal != null && !flashReveal.IsRevealed)
            return false;

        if (uvClue != null && !uvClue.HasBeenRevealed)
            return false;

        if (requiredReveals != null)
        {
            foreach (FlashRevealObject reveal in requiredReveals)
            {
                if (reveal == null || !reveal.IsRevealed)
                    return false;
            }
        }

        return true;
    }

    private bool CheckPressurePlates()
    {
        if (pressurePlates == null || pressurePlates.Length == 0)
            return true;

        if (correctPlateStates == null ||
            pressurePlates.Length != correctPlateStates.Length)
            return false;

        for (int i = 0; i < pressurePlates.Length; i++)
        {
            if (pressurePlates[i] == null)
                return false;

            if (pressurePlates[i].IsActivated != correctPlateStates[i])
                return false;
        }

        return true;
    }

    private bool CheckBraziers()
    {
        if (requiredBraziers == null)
            return true;

        foreach (IgnitableObject brazier in requiredBraziers)
        {
            if (brazier == null || !brazier.IsLit)
                return false;
        }

        return true;
    }

    private void UpdateVisuals()
    {
        Color currentColor;

        if (IsActivated || permanentlyCompleted)
        {
            currentColor = activeColor;
        }
        else if (leverController != null &&
                 leverController.CanActivate())
        {
            currentColor = readyColor;
        }
        else
        {
            currentColor = inactiveColor;
        }

        if (leverSpriteRenderer != null)
        {
            leverSpriteRenderer.sprite =
                IsActivated || permanentlyCompleted
                ? unlockedSprite
                : lockedSprite;

            leverSpriteRenderer.color = currentColor;
        }
        else if (leverRenderer != null)
        {
            leverRenderer.material.color = currentColor;
        }
    }
}