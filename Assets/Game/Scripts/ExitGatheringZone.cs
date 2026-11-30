using UnityEngine;

public class ExitGatheringZone : MonoBehaviour
{
    [Header("Exit")]
    [SerializeField] private ExitDoor exitDoor;
    [SerializeField] private BoxCollider gatheringZone;

    [Header("Requirements")]
    [SerializeField] private int requiredPlayers = 4;

    private int previousPlayerCount = -1;

    public bool IsReady { get; private set; }

    private void Update()
    {
        if (exitDoor == null ||
            gatheringZone == null ||
            !exitDoor.IsUnlocked)
        {
            IsReady = false;
            return;
        }

        PlayerHealth[] players =
            FindObjectsByType<PlayerHealth>(
                FindObjectsSortMode.None
            );

        int playersInside = 0;

        foreach (PlayerHealth player in players)
        {
            if (player.IsDowned)
                continue;

            if (gatheringZone.bounds.Contains(
                player.transform.position))
            {
                playersInside++;
            }
        }

        if (playersInside != previousPlayerCount)
        {
            Debug.Log(
                $"Players ready: {playersInside}/{requiredPlayers}"
            );

            previousPlayerCount = playersInside;
        }

        bool allPlayersReady =
            playersInside >= requiredPlayers;

        if (allPlayersReady && !IsReady)
        {
            Debug.Log("All players ready! Proceed to next room.");
        }

        IsReady = allPlayersReady;
    }
}