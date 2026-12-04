
using UnityEngine;
using UnityEngine.InputSystem;

public class SoloTestingManager : MonoBehaviour
{
    [Header("Testing Settings")]
    [SerializeField] private bool enableEditorTesting = true;
    [SerializeField] private bool enableSoloTesting = true;

    [Header("Multiplayer Manager")]
    [SerializeField] private PlayerInputManager inputManager;

    private PlayerInput[] players = new PlayerInput[4];

    private int activePlayerIndex = -1;
    private bool soloTestingActive;

    private void Start()
    {
        if (inputManager == null)
        {
            Debug.LogError("Player Input Manager is missing!");
            return;
        }

        // Normal gameplay takes priority over testing.
        if (MultiplayerSession.Players.Count == 4)
        {
            SpawnSelectedPlayers();
            return;
        }

#if UNITY_EDITOR
        if (enableEditorTesting)
        {
            if (enableSoloTesting)
            {
                StartSoloTesting();
            }
            else
            {
                inputManager.EnableJoining();
                Debug.Log("Multiplayer testing enabled!");
            }

            return;
        }
#endif

        inputManager.DisableJoining();

        Debug.LogWarning("No multiplayer session found!");
    }

    private void SpawnSelectedPlayers()
    {
        inputManager.DisableJoining();

        foreach (MultiplayerSession.PlayerData data
                 in MultiplayerSession.Players)
        {
            PlayerInput player = inputManager.JoinPlayer(
                playerIndex: data.playerIndex,
                pairWithDevices: data.devices
            );

            if (player == null)
            {
                Debug.LogError(
                    "Failed to spawn Player " +
                    (data.playerIndex + 1)
                );

                continue;
            }

            players[data.playerIndex] = player;

            PlayerCharacter character =
                player.GetComponent<PlayerCharacter>();

            if (character != null)
            {
                character.SetCharacter(
                    (PlayerCharacter.CharacterType)
                    data.characterIndex
                );
            }

            Debug.Log(
                "Spawned Player " +
                (data.playerIndex + 1) +
                " as " +
                (PlayerCharacter.CharacterType)
                data.characterIndex
            );
        }

        inputManager.DisableJoining();
    }

    private void StartSoloTesting()
    {
        if (Keyboard.current == null ||
            Mouse.current == null)
        {
            Debug.LogError("Keyboard or mouse not detected!");
            return;
        }

        soloTestingActive = true;

        for (int i = 0; i < players.Length; i++)
        {
            PlayerInput player = inputManager.JoinPlayer(
                playerIndex: i,
                pairWithDevice: Keyboard.current
            );

            if (player == null)
            {
                Debug.LogError(
                    "Failed to spawn Player " + (i + 1)
                );

                continue;
            }

            players[i] = player;

            PlayerCharacter character =
                player.GetComponent<PlayerCharacter>();

            if (character != null)
            {
                character.SetCharacter(
                    (PlayerCharacter.CharacterType)i
                );
            }

            player.DeactivateInput();
        }

        inputManager.DisableJoining();

        SwitchPlayer(0);

        Debug.Log("Solo testing enabled!");
    }

    private void Update()
    {
        // Prevent character switching while paused.
        if (PauseManager.IsPaused)
            return;

        if (!soloTestingActive ||
            Keyboard.current == null)
            return;

        if (Keyboard.current.digit1Key.wasPressedThisFrame)
            SwitchPlayer(0);

        if (Keyboard.current.digit2Key.wasPressedThisFrame)
            SwitchPlayer(1);

        if (Keyboard.current.digit3Key.wasPressedThisFrame)
            SwitchPlayer(2);

        if (Keyboard.current.digit4Key.wasPressedThisFrame)
            SwitchPlayer(3);
    }

    private void SwitchPlayer(int index)
    {
        if (index < 0 || index >= players.Length)
            return;

        if (players[index] == null)
            return;

        if (activePlayerIndex == index)
            return;

        // Release control of the previous player.
        if (activePlayerIndex >= 0)
        {
            PlayerInput previousPlayer =
                players[activePlayerIndex];

            if (previousPlayer != null)
            {
                PlayerCharacter previousCharacter =
                    previousPlayer.GetComponent<PlayerCharacter>();

                if (previousCharacter != null)
                {
                    previousCharacter.ReleaseHeldAbilities();
                }

                previousPlayer.DeactivateInput();
            }
        }

        // Give control to the selected player.
        PlayerInput newPlayer = players[index];

        newPlayer.ActivateInput();

        activePlayerIndex = index;

        PlayerCharacter character =
            newPlayer.GetComponent<PlayerCharacter>();

        if (character != null)
        {
            Debug.Log(
                "Now controlling Player " +
                (index + 1) +
                ": " +
                character.SelectedCharacter
            );
        }
    }
}
