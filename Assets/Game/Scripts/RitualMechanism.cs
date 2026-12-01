using UnityEngine;

public class RitualMechanism : PuzzleInteractable
{
    [Header("Flash Camera Requirements")]
    [SerializeField] private FlashRevealObject flashReveal;
    [SerializeField] private UVRevealObject uvClue;

    [Header("Pressure Plate Requirements")]
    [SerializeField] private PressurePlate[] pressurePlates;

    [Header("Candle Requirements")]
    [SerializeField] private IgnitableObject[] ritualCandles;

    [SerializeField]
    private bool[] correctCandleStates =
        new bool[] { true, false, false, true };

    private bool isCompleted;

    public bool IsCompleted => isCompleted;

    public override bool CanInteract()
    {
        return !isCompleted &&
               flashReveal != null &&
               flashReveal.IsRevealed;
    }

    public override void Interact()
    {
        if (!CanInteract())
            return;

        if (uvClue == null || !uvClue.HasBeenRevealed)
        {
            Debug.Log("The ritual instructions have not been discovered!");
            return;
        }

        if (!CheckPressurePlates())
        {
            Debug.Log("Both pressure plates must be activated!");
            return;
        }

        if (!CheckCandles())
        {
            Debug.Log("The ritual candles are incorrect!");
            return;
        }

        CompleteRitual();
    }

    private bool CheckPressurePlates()
    {
        if (pressurePlates == null ||
            pressurePlates.Length != 2)
            return false;

        foreach (PressurePlate plate in pressurePlates)
        {
            if (plate == null || !plate.IsActivated)
                return false;
        }

        return true;
    }

    private bool CheckCandles()
    {
        if (ritualCandles == null ||
            correctCandleStates == null ||
            ritualCandles.Length != 4 ||
            ritualCandles.Length != correctCandleStates.Length)
        {
            return false;
        }

        for (int i = 0; i < ritualCandles.Length; i++)
        {
            if (ritualCandles[i] == null)
                return false;

            if (ritualCandles[i].IsLit != correctCandleStates[i])
                return false;
        }

        return true;
    }

    private void CompleteRitual()
    {
        isCompleted = true;

        Debug.Log("RITUAL COMPLETED!");
    }
}