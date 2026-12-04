
public static class RoomCheckpoint
{
    public static int CurrentRoomIndex { get; private set; }

    public static void SaveCheckpoint(int roomIndex)
    {
        CurrentRoomIndex = roomIndex;
    }

    public static void Clear()
    {
        CurrentRoomIndex = 0;
    }
}
