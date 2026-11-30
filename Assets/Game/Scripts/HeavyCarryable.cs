using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class HeavyCarryable : MonoBehaviour
{
    private Rigidbody rb;
    private Transform originalParent;

    public bool IsCarried { get; private set; }

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        originalParent = transform.parent;
    }

    public void PickUp(Transform carryPoint)
    {
        if (IsCarried)
            return;

        IsCarried = true;

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        rb.isKinematic = true;
        rb.useGravity = false;

        transform.SetParent(carryPoint);
        transform.localPosition = Vector3.zero;
        transform.localRotation = Quaternion.identity;
    }

    public void Drop(Vector3 position, Quaternion rotation)
    {
        transform.SetParent(originalParent, true);

        transform.SetPositionAndRotation(
            position,
            rotation
        );

        rb.position = position;
        rb.rotation = rotation;

        rb.isKinematic = false;
        rb.useGravity = true;

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        IsCarried = false;
    }

    public void Drop()
    {
        Drop(transform.position, transform.rotation);
    }
}