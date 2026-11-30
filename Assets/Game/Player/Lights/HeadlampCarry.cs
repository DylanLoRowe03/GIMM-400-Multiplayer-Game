using UnityEngine;

public class HeadlampCarry : MonoBehaviour
{
    [Header("Carry Settings")]
    [SerializeField] private float pickupRange = 2f;
    [SerializeField]
    private Vector3 carryOffset =
        new Vector3(0f, 0.5f, 1f);

    [Header("Drop Settings")]
    [SerializeField] private float dropDistance = 2.5f;
    [SerializeField] private float dropHeight = 1.05f;

    private HeavyCarryable carriedObject;
    private Transform carryPoint;

    private void Awake()
    {
        GameObject point = new GameObject("CarryPoint");
        carryPoint = point.transform;

        carryPoint.SetParent(transform);
        carryPoint.localPosition = carryOffset;
        carryPoint.localRotation = Quaternion.identity;
    }

    public void TryCarry()
    {
        if (carriedObject != null)
        {
            DropCarriedObject();
            return;
        }

        HeavyCarryable[] objects =
            FindObjectsByType<HeavyCarryable>(
                FindObjectsSortMode.None
            );

        HeavyCarryable closestObject = null;
        float closestDistance = pickupRange;

        foreach (HeavyCarryable obj in objects)
        {
            if (obj.IsCarried)
                continue;

            float distance = Vector3.Distance(
                transform.position,
                obj.transform.position
            );

            if (distance <= closestDistance)
            {
                closestDistance = distance;
                closestObject = obj;
            }
        }

        if (closestObject != null)
        {
            carriedObject = closestObject;
            carriedObject.PickUp(carryPoint);

            Debug.Log("Picked up heavy object!");
        }
        else
        {
            Debug.Log("No heavy object in range.");
        }
    }

    public void DropCarriedObject()
    {
        if (carriedObject == null)
            return;

        Vector3 forward = transform.forward;
        forward.y = 0f;
        forward.Normalize();

        Vector3 dropPosition =
            transform.position + forward * dropDistance;

        dropPosition.y = transform.position.y + dropHeight;

        Quaternion dropRotation =
            Quaternion.LookRotation(forward);

        carriedObject.Drop(dropPosition, dropRotation);

        carriedObject = null;

        Debug.Log("Dropped heavy object!");
    }
}