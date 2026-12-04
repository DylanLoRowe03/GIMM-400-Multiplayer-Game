
using UnityEngine;
using UnityEngine.InputSystem;

public class MultiplayerSpawnManager : MonoBehaviour
{
    [SerializeField] private Transform[] spawnPoints;

    public void OnPlayerJoined(PlayerInput playerInput)
    {
        int playerIndex = playerInput.playerIndex;

        Transform spawnPoint = null;

        // Use the current room's arrival points
        // when restarting a later room.
        if (RoomManager.Instance != null &&
            RoomManager.Instance.CurrentRoomIndex > 0)
        {
            spawnPoint =
                RoomManager.Instance.GetPlayerArrivalPoint(
                    playerIndex
                );
        }
        else if (playerIndex >= 0 &&
                 playerIndex < spawnPoints.Length)
        {
            spawnPoint = spawnPoints[playerIndex];
        }

        if (spawnPoint == null)
        {
            Debug.LogError(
                "Missing spawn point for Player " +
                (playerIndex + 1)
            );

            return;
        }

        CharacterController controller =
            playerInput.GetComponent<CharacterController>();

        bool controllerWasEnabled =
            controller != null && controller.enabled;

        if (controllerWasEnabled)
        {
            controller.enabled = false;
        }

        playerInput.transform.SetPositionAndRotation(
            spawnPoint.position,
            spawnPoint.rotation
        );

        if (controllerWasEnabled)
        {
            controller.enabled = true;
        }
    }
}
