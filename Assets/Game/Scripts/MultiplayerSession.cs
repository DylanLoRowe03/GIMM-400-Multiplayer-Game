
using UnityEngine.InputSystem;
using System.Collections.Generic;

public static class MultiplayerSession
{
    public class PlayerData
    {
        public int playerIndex;
        public int characterIndex;
        public InputDevice[] devices;
    }

    public static List<PlayerData> Players =
        new List<PlayerData>();

    public static void Clear()
    {
        Players.Clear();
    }
}
