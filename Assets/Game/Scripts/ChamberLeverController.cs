
using UnityEngine;

public class ChamberLeverController : MonoBehaviour
{
    [Header("Chamber Levers")]
    [SerializeField] private ChamberLever leftLever;
    [SerializeField] private ChamberLever rightLever;

    [Header("Synchronization Settings")]
    [SerializeField] private float synchronizationWindow = 3f;

    private bool timerRunning;
    private float remainingTime;

    public bool IsCompleted { get; private set; }

    private void Update()
    {
        if (IsCompleted)
            return;

        if (leftLever == null || rightLever == null)
            return;

        if (!leftLever.RequirementsMet() ||
            !rightLever.RequirementsMet())
        {
            ResetLevers();
            return;
        }

        if (timerRunning)
        {
            remainingTime -= Time.deltaTime;

            if (remainingTime <= 0f)
            {
                ResetLevers();
                Debug.Log("Lever synchronization failed!");
            }
        }
    }

    public bool CanActivate()
    {
        return !IsCompleted &&
               leftLever != null &&
               rightLever != null &&
               leftLever.RequirementsMet() &&
               rightLever.RequirementsMet();
    }

    public void NotifyLeverActivated()
    {
        if (!CanActivate())
        {
            ResetLevers();
            return;
        }

        if (leftLever.IsActivated && rightLever.IsActivated)
        {
            CompletePuzzle();
            return;
        }

        if (!timerRunning)
        {
            timerRunning = true;
            remainingTime = synchronizationWindow;

            Debug.Log("Activate the other lever within " +
                      synchronizationWindow + " seconds!");
        }
    }

    private void ResetLevers()
    {
        timerRunning = false;
        remainingTime = 0f;

        if (leftLever != null)
            leftLever.ResetLever();

        if (rightLever != null)
            rightLever.ResetLever();
    }

    private void CompletePuzzle()
    {
        IsCompleted = true;
        timerRunning = false;

        leftLever.CompleteLever();
        rightLever.CompleteLever();

        Debug.Log("ROOM03 LEVER PUZZLE COMPLETED!");
    }
}
