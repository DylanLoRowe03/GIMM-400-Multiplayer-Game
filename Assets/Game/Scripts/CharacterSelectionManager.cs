
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class CharacterSelectionManager : MonoBehaviour
{
    [System.Serializable]
    public class CharacterInfo
    {
        public string characterName;
        public Sprite portrait;

        [TextArea]
        public string description;
    }

    [Header("Player Panels")]
    [SerializeField]
    private CharacterSelectionPanel[] playerPanels;

    [Header("Characters")]
    [SerializeField]
    private CharacterInfo[] characters;

    private class LobbyPlayer
    {
        public InputDevice device;
        public int characterIndex;
        public bool isReady;
        public bool stickHeld;
    }

    private LobbyPlayer[] players = new LobbyPlayer[4];

    private bool loadingScene;

    private void Start()
    {
        MultiplayerSession.Clear();

        for (int i = 0; i < playerPanels.Length; i++)
        {
            playerPanels[i].SetWaiting(i);
        }
    }

    private void Update()
    {
        if (loadingScene)
            return;

        HandleJoining();
        CheckAllReady();
    }

    private void HandleJoining()
    {
        Keyboard keyboard = Keyboard.current;

        if (keyboard != null)
        {
            int index = FindPlayer(keyboard);

            if (index == -1)
            {
                if (keyboard.eKey.wasPressedThisFrame)
                    JoinPlayer(keyboard);
            }
            else
            {
                HandleKeyboard(index, keyboard);
            }
        }

        foreach (Gamepad gamepad in Gamepad.all)
        {
            int index = FindPlayer(gamepad);

            if (index == -1)
            {
                if (gamepad.buttonSouth.wasPressedThisFrame)
                    JoinPlayer(gamepad);
            }
            else
            {
                HandleGamepad(index, gamepad);
            }
        }
    }

    private int FindPlayer(InputDevice device)
    {
        for (int i = 0; i < players.Length; i++)
        {
            if (players[i] != null &&
                players[i].device == device)
            {
                return i;
            }
        }

        return -1;
    }

    private void JoinPlayer(InputDevice device)
    {
        for (int i = 0; i < players.Length; i++)
        {
            if (players[i] != null)
                continue;

            players[i] = new LobbyPlayer
            {
                device = device,
                characterIndex = 0,
                isReady = false
            };

            for (int c = 0; c < characters.Length; c++)
            {
                if (IsCharacterAvailable(c, i))
                {
                    players[i].characterIndex = c;
                    break;
                }
            }

            UpdatePanel(i);

            Debug.Log(
                "Player " + (i + 1) +
                " joined using " + device.displayName
            );

            return;
        }
    }

    private void HandleKeyboard(
        int index, Keyboard keyboard)
    {
        if (keyboard.qKey.wasPressedThisFrame)
        {
            CancelReady(index);
            return;
        }

        if (players[index].isReady)
            return;

        if (keyboard.aKey.wasPressedThisFrame)
            CycleCharacter(index, -1);

        if (keyboard.dKey.wasPressedThisFrame)
            CycleCharacter(index, 1);

        if (keyboard.eKey.wasPressedThisFrame)
            ConfirmCharacter(index);
    }

    private void HandleGamepad(
        int index, Gamepad gamepad)
    {
        LobbyPlayer player = players[index];

        if (gamepad.buttonEast.wasPressedThisFrame)
        {
            CancelReady(index);
            return;
        }

        if (player.isReady)
            return;

        float horizontal = gamepad.leftStick.x.ReadValue();

        if (Mathf.Abs(horizontal) < 0.3f)
            player.stickHeld = false;

        if (!player.stickHeld)
        {
            if (horizontal > 0.6f)
            {
                CycleCharacter(index, 1);
                player.stickHeld = true;
            }
            else if (horizontal < -0.6f)
            {
                CycleCharacter(index, -1);
                player.stickHeld = true;
            }
        }

        if (gamepad.buttonSouth.wasPressedThisFrame)
            ConfirmCharacter(index);
    }

    private void CycleCharacter(int index, int direction)
    {
        LobbyPlayer player = players[index];

        int next = player.characterIndex;

        for (int i = 0; i < characters.Length; i++)
        {
            next = (next + direction + characters.Length)
                % characters.Length;

            if (IsCharacterAvailable(next, index))
            {
                player.characterIndex = next;
                UpdatePanel(index);
                return;
            }
        }
    }

    private bool IsCharacterAvailable(
        int characterIndex, int requestingPlayer)
    {
        for (int i = 0; i < players.Length; i++)
        {
            if (i == requestingPlayer ||
                players[i] == null)
                continue;

            if (players[i].isReady &&
                players[i].characterIndex == characterIndex)
            {
                return false;
            }
        }

        return true;
    }

    private void ConfirmCharacter(int index)
    {
        LobbyPlayer player = players[index];

        if (!IsCharacterAvailable(
            player.characterIndex, index))
        {
            CycleCharacter(index, 1);
            return;
        }

        player.isReady = true;
        playerPanels[index].SetReady(true);

        // Move other unconfirmed players off
        // the newly reserved character.
        for (int i = 0; i < players.Length; i++)
        {
            if (i == index || players[i] == null)
                continue;

            if (!players[i].isReady &&
                players[i].characterIndex ==
                player.characterIndex)
            {
                CycleCharacter(i, 1);
            }
        }
    }

    private void CancelReady(int index)
    {
        players[index].isReady = false;
        playerPanels[index].SetReady(false);
    }

    private void UpdatePanel(int index)
    {
        CharacterInfo character =
            characters[players[index].characterIndex];

        playerPanels[index].SetCharacter(
            character.portrait,
            character.characterName,
            character.description
        );
    }

    private void CheckAllReady()
    {
        foreach (LobbyPlayer player in players)
        {
            if (player == null || !player.isReady)
                return;
        }

        loadingScene = true;

        MultiplayerSession.Clear();

        for (int i = 0; i < players.Length; i++)
        {
            InputDevice[] devices;

            if (players[i].device is Keyboard &&
                Mouse.current != null)
            {
                devices = new InputDevice[]
                {
                    players[i].device,
                    Mouse.current
                };
            }
            else
            {
                devices = new InputDevice[]
                {
                    players[i].device
                };
            }

            MultiplayerSession.Players.Add(
                new MultiplayerSession.PlayerData
                {
                    playerIndex = i,
                    characterIndex =
                        players[i].characterIndex,
                    devices = devices
                }
            );
        }

        Debug.Log("All four players ready!");

        SceneManager.LoadScene("Intro");
    }
}
