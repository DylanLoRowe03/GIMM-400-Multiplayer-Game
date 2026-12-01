using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;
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
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    private void Start()
    {
        SetFadeAlpha(0f);
    }

    private void Update()
    {
        if (isTransitioning || rooms.Length == 0)
            return;

        RoomData currentRoom = rooms[currentRoomIndex];

        if (currentRoom == null ||
            currentRoom.exitTrigger == null)
            return;

        if (currentRoom.exitTrigger.TransitionRequested)
        {
            StartCoroutine(TransitionToNextRoom());
        }
    }

    private IEnumerator TransitionToNextRoom()
    {
        isTransitioning = true;

        int nextRoomIndex = currentRoomIndex + 1;

        if (nextRoomIndex >= rooms.Length)
        {
            Debug.Log("All rooms completed!");
            yield break;
        }

        RoomData currentRoom = rooms[currentRoomIndex];
        RoomData nextRoom = rooms[nextRoomIndex];

        if (nextRoom == null ||
            nextRoom.cameraPosition == null)
        {
            Debug.LogError("Next room is not configured!");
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
                yield break;
            }
        }

        // Fade both monitors to black
        yield return FadeScreens(0f, 1f);

        // Drop carried objects in the current room
        DropCarriedObjects();

        // Update the current room
        currentRoomIndex = nextRoomIndex;

        // Activate the next room
        nextRoom.gameObject.SetActive(true);

        // Move shared objects into the next room
        TeleportPlayers(nextRoom);
        TeleportDog(nextRoom);
        MoveCamera(nextRoom);

        // Disable the previous room and its vampires
        currentRoom.gameObject.SetActive(false);

        // Briefly hold the black screen
        yield return new WaitForSecondsRealtime(
            blackScreenDuration
        );

        // Fade into the next room
        yield return FadeScreens(1f, 0f);

        isTransitioning = false;

        Debug.Log("Entered " + nextRoom.gameObject.name);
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
            return;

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
            Debug.LogWarning("No NavMesh at dog arrival point!");
        }
    }

    private void MoveCamera(RoomData nextRoom)
    {
        if (mainCamera == null ||
            nextRoom.cameraPosition == null)
            return;

        mainCamera.transform.SetPositionAndRotation(
            nextRoom.cameraPosition.position,
            nextRoom.cameraPosition.rotation
        );
    }
}