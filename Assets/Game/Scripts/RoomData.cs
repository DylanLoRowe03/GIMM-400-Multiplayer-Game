using UnityEngine;

public class RoomData : MonoBehaviour
{
    [Header("Room Exit")]
    public ExitTrigger exitTrigger;

    [Header("Arrival Points")]
    public Transform[] playerArrivalPoints;
    public Transform dogArrivalPoint;

    [Header("Camera")]
    public Transform cameraPosition;
}