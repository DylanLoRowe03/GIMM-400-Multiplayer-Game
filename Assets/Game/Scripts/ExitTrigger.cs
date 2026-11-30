using UnityEngine;

public class ExitTrigger : MonoBehaviour
{
    [Header("Exit")]
    [SerializeField] private ExitDoor exitDoor;

    public bool TransitionRequested { get; private set; }

    private void OnTriggerEnter(Collider other)
    {
        TryTransition(other);
    }

    private void OnTriggerStay(Collider other)
    {
        TryTransition(other);
    }

    private void TryTransition(Collider other)
    {
        if (TransitionRequested ||
            exitDoor == null ||
            !exitDoor.IsUnlocked)
        {
            return;
        }

        PlayerHealth player =
            other.GetComponentInParent<PlayerHealth>();

        if (player == null || player.IsDowned)
            return;

        TransitionRequested = true;

        Debug.Log("Player reached exit! Moving to next room.");
    }
}