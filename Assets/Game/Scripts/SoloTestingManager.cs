
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Users;

public class SoloTestingManager : MonoBehaviour
{
    [Header("Testing Settings")]
    [SerializeField] private bool enableEditorTesting = true;
    [SerializeField] private bool enableSoloTesting = true;
    [SerializeField] private bool enableBuildTesting = true;

    [Header("Multiplayer Manager")]
    [SerializeField] private PlayerInputManager inputManager;

    private PlayerInput[] players = new PlayerInput[4];

    private InputDevice[][] originalDevices =
        new InputDevice[4][];

    private int activePlayerIndex = -1;
    private bool soloTestingActive;
    private bool normalMultiplayerSession;

    private void Start()
    {
        if (inputManager == null)
        {
            Debug.LogError("Player Input Manager is missing!");
            return;
        }

        if (MultiplayerSession.Players.Count == 4)
        {
            normalMultiplayerSession = true;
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
                continue;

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
        }

        inputManager.DisableJoining();
    }

    private void StartSoloTesting()
    {
        if (Keyboard.current == null ||
            Mouse.current == null)
            return;

        soloTestingActive = true;

        for (int i = 0; i < players.Length; i++)
        {
            PlayerInput player = inputManager.JoinPlayer(
                playerIndex: i,
                pairWithDevice: Keyboard.current
            );

            if (player == null)
                continue;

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
        if (PauseManager.IsPaused)
            return;

        if (Keyboard.current == null)
            return;

        if (enableBuildTesting &&
            normalMultiplayerSession &&
            Keyboard.current.lKey.wasPressedThisFrame)
        {
            if (soloTestingActive)
                ExitBuildSoloTesting();
            else
                EnterBuildSoloTesting();
        }

        if (!soloTestingActive)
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

    private void EnterBuildSoloTesting()
    {
        if (Keyboard.current == null ||
            Mouse.current == null)
            return;

        for (int i = 0; i < players.Length; i++)
        {
            if (players[i] == null)
                return;
        }

        // Save original devices.
        for (int i = 0; i < players.Length; i++)
        {
            PlayerInput player = players[i];

            originalDevices[i] =
                new InputDevice[player.devices.Count];

            for (int j = 0; j < player.devices.Count; j++)
            {
                originalDevices[i][j] =
                    player.devices[j];
            }
        }

        // Disable input and unpair all devices.
        foreach (PlayerInput player in players)
        {
            ReleasePlayerInput(player);

            player.user.UnpairDevices();
        }

        soloTestingActive = true;
        activePlayerIndex = -1;

        SwitchPlayer(0);

        Debug.Log("Build solo testing enabled!");
    }

    private void ExitBuildSoloTesting()
    {
        foreach (PlayerInput player in players)
        {
            if (player == null)
                continue;

            ReleasePlayerInput(player);

            player.user.UnpairDevices();
        }

        soloTestingActive = false;
        activePlayerIndex = -1;

        // Restore original devices.
        for (int i = 0; i < players.Length; i++)
        {
            PlayerInput player = players[i];

            if (player == null)
                continue;

            if (originalDevices[i] != null)
            {
                foreach (InputDevice device
                         in originalDevices[i])
                {
                    InputUser.PerformPairingWithDevice(
                        device,
                        player.user
                    );
                }
            }

            player.ActivateInput();
        }

        Debug.Log("Normal multiplayer controls restored!");
    }

    private void ReleasePlayerInput(PlayerInput player)
    {
        if (player == null)
            return;

        PlayerCharacter character =
            player.GetComponent<PlayerCharacter>();

        if (character != null)
        {
            character.ReleaseHeldAbilities();
        }

        player.DeactivateInput();
    }

    private void SwitchPlayer(int index)
    {
        if (index < 0 || index >= players.Length)
            return;

        if (players[index] == null)
            return;

        if (activePlayerIndex == index)
            return;

        if (Keyboard.current == null ||
            Mouse.current == null)
            return;

        // Release the previous player.
        if (activePlayerIndex >= 0)
        {
            PlayerInput previousPlayer =
                players[activePlayerIndex];

            ReleasePlayerInput(previousPlayer);

            if (normalMultiplayerSession)
            {
                previousPlayer.user.UnpairDevices();
            }
        }

        PlayerInput newPlayer = players[index];

        // Directly assign keyboard and mouse.
        if (normalMultiplayerSession)
        {
            newPlayer.user.UnpairDevices();

            InputUser.PerformPairingWithDevice(
                Keyboard.current,
                newPlayer.user
            );

            InputUser.PerformPairingWithDevice(
                Mouse.current,
                newPlayer.user
            );
        }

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
