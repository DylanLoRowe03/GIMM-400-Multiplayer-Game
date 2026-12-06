
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using System.Collections;

public class RoomManager : MonoBehaviour
{
    [Header("Rooms")]
    [SerializeField] private RoomData[] rooms;

    [Header("Shared Objects")]
    [SerializeField] private GameObject dog;
    [SerializeField] private Camera mainCamera;

    [Header("Screen Transition")]
    [SerializeField] private CanvasGroup monitor1Fade;
    [SerializeField] private CanvasGroup monitor2Fade;
    [SerializeField] private float fadeDuration = 0.5f;
    [SerializeField] private float blackScreenDuration = 0.2f;

    private int currentRoomIndex = 0;
    private bool isTransitioning;

    public static RoomManager Instance { get; private set; }

    public int CurrentRoomIndex => currentRoomIndex;
    public bool IsTransitioning => isTransitioning;

    public Transform CurrentRoomTransform =>
        rooms != null &&
        currentRoomIndex >= 0 &&
        currentRoomIndex < rooms.Length &&
        rooms[currentRoomIndex] != null
            ? rooms[currentRoomIndex].transform
            : null;

    private void Awake()
    {
        Instance = this;

        currentRoomIndex = RoomCheckpoint.CurrentRoomIndex;

        if (rooms == null || rooms.Length == 0)
            return;

        currentRoomIndex = Mathf.Clamp(
            currentRoomIndex,
            0,
            rooms.Length - 1
        );

        for (int i = 0; i < rooms.Length; i++)
        {
            if (rooms[i] != null)
            {
                rooms[i].gameObject.SetActive(
                    i == currentRoomIndex
                );
            }
        }
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    private void Start()
    {
        SetFadeAlpha(0f);

        if (currentRoomIndex > 0)
        {
            RestoreCheckpointRoom();
        }
    }

    private void RestoreCheckpointRoom()
    {
        RoomData room = rooms[currentRoomIndex];

        if (room == null)
            return;

        MoveCamera(room);

        if (dog != null)
        {
            dog.SetActive(true);
            TeleportDog(room);
        }

        Debug.Log(
            "Restored checkpoint: Room " +
            (currentRoomIndex + 1)
        );
    }

    public Transform GetPlayerArrivalPoint(int playerIndex)
    {
        if (rooms == null || rooms.Length == 0)
            return null;

        RoomData room = rooms[currentRoomIndex];

        if (room == null ||
            room.playerArrivalPoints == null ||
            playerIndex < 0 ||
            playerIndex >= room.playerArrivalPoints.Length)
        {
            return null;
        }

        return room.playerArrivalPoints[playerIndex];
    }

    private void Update()
    {
        if (PauseManager.IsPaused ||
            isTransitioning ||
            rooms == null ||
            rooms.Length == 0)
        {
            return;
        }

        RoomData currentRoom = rooms[currentRoomIndex];

        if (currentRoom == null ||
            currentRoom.exitTrigger == null)
        {
            return;
        }

        if (currentRoom.exitTrigger.TransitionRequested)
        {
            StartCoroutine(TransitionToNextRoom());
        }
    }

    private IEnumerator TransitionToNextRoom()
    {
        isTransitioning = true;

        int nextRoomIndex = currentRoomIndex + 1;

        // The final room has been completed.
        if (nextRoomIndex >= rooms.Length)
        {
            yield return CompleteGame();
            yield break;
        }

        RoomData currentRoom = rooms[currentRoomIndex];
        RoomData nextRoom = rooms[nextRoomIndex];

        if (nextRoom == null ||
            nextRoom.cameraPosition == null)
        {
            Debug.LogError("Next room is not configured!");
            isTransitioning = false;
            yield break;
        }

        foreach (PlayerInput player in PlayerInput.all)
        {
            int index = player.playerIndex;

            if (nextRoom.playerArrivalPoints == null ||
                index < 0 ||
                index >= nextRoom.playerArrivalPoints.Length ||
                nextRoom.playerArrivalPoints[index] == null)
            {
                Debug.LogError("Missing player arrival point!");
                isTransitioning = false;
                yield break;
            }
        }

        yield return FadeScreens(0f, 1f);

        DropCarriedObjects();

        currentRoomIndex = nextRoomIndex;

        RoomCheckpoint.SaveCheckpoint(currentRoomIndex);

        nextRoom.gameObject.SetActive(true);

        TeleportPlayers(nextRoom);
        TeleportDog(nextRoom);
        MoveCamera(nextRoom);

        currentRoom.gameObject.SetActive(false);

        RestoreAllPlayers();

        yield return new WaitForSecondsRealtime(
            blackScreenDuration
        );

        yield return FadeScreens(1f, 0f);

        isTransitioning = false;

        Debug.Log("Entered " + nextRoom.gameObject.name);
    }

    private IEnumerator CompleteGame()
    {
        Debug.Log("All rooms completed!");

        // Freeze gameplay during the final transition.
        Time.timeScale = 0f;

        foreach (PlayerInput player in PlayerInput.all)
        {
            PlayerCharacter character =
                player.GetComponent<PlayerCharacter>();

            if (character != null)
            {
                character.ReleaseHeldAbilities();
            }

            player.DeactivateInput();
        }

        // Fade both monitors to black.
        yield return FadeScreens(0f, 1f);

        yield return new WaitForSecondsRealtime(
            blackScreenDuration
        );

        // Reset the session for the next playthrough.
        MultiplayerSession.Clear();
        RoomCheckpoint.Clear();

        Time.timeScale = 1f;

        // Play the ending cinematic.
        SceneManager.LoadScene("Outro");
    }

    private void RestoreAllPlayers()
    {
        foreach (PlayerInput player in PlayerInput.all)
        {
            PlayerHealth health =
                player.GetComponent<PlayerHealth>();

            PlayerLightResource lightResource =
                player.GetComponent<PlayerLightResource>();

            if (health != null)
            {
                health.RestoreFullHealth();
            }

            if (lightResource != null)
            {
                lightResource.RestoreResource(
                    lightResource.MaxResource
                );
            }
        }

        Debug.Log(
            "All player health and light resources restored!"
        );
    }

    private IEnumerator FadeScreens(float start, float end)
    {
        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;

            float alpha = Mathf.Lerp(
                start,
                end,
                elapsed / fadeDuration
            );

            SetFadeAlpha(alpha);

            yield return null;
        }

        SetFadeAlpha(end);
    }

    private void SetFadeAlpha(float alpha)
    {
        if (monitor1Fade != null)
            monitor1Fade.alpha = alpha;

        if (monitor2Fade != null)
            monitor2Fade.alpha = alpha;
    }

    private void DropCarriedObjects()
    {
        foreach (PlayerInput player in PlayerInput.all)
        {
            HeadlampCarry carry =
                player.GetComponent<HeadlampCarry>();

            if (carry != null)
            {
                carry.DropCarriedObject();
            }
        }
    }

    private void TeleportPlayers(RoomData nextRoom)
    {
        foreach (PlayerInput player in PlayerInput.all)
        {
            int index = player.playerIndex;

            Transform arrivalPoint =
                nextRoom.playerArrivalPoints[index];

            CharacterController controller =
                player.GetComponent<CharacterController>();

            bool controllerWasEnabled =
                controller != null && controller.enabled;

            if (controllerWasEnabled)
                controller.enabled = false;

            player.transform.SetPositionAndRotation(
                arrivalPoint.position,
                arrivalPoint.rotation
            );

            if (controllerWasEnabled)
                controller.enabled = true;
        }
    }

    private void TeleportDog(RoomData nextRoom)
    {
        if (dog == null ||
            nextRoom.dogArrivalPoint == null ||
            !dog.activeInHierarchy)
        {
            return;
        }

        NavMeshAgent agent =
            dog.GetComponent<NavMeshAgent>();

        if (agent == null)
            return;

        NavMeshHit hit;

        if (NavMesh.SamplePosition(
            nextRoom.dogArrivalPoint.position,
            out hit,
            2f,
            NavMesh.AllAreas))
        {
            if (agent.Warp(hit.position))
            {
                agent.ResetPath();
            }
            else
            {
                Debug.LogWarning("Dog teleport failed!");
            }
        }
        else
        {
            Debug.LogWarning(
                "No NavMesh at dog arrival point!"
            );
        }
    }

    private void MoveCamera(RoomData nextRoom)
    {
        if (mainCamera == null ||
            nextRoom.cameraPosition == null)
        {
            return;
        }

        mainCamera.transform.SetPositionAndRotation(
            nextRoom.cameraPosition.position,
            nextRoom.cameraPosition.rotation
        );
    }
}
