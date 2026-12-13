using UnityEngine;
using UnityEngine.AI;

public class VampireDirectionalFlip : MonoBehaviour
{
    private NavMeshAgent agent;
    private Vector3 previousPosition;
    private float originalScaleX;

    private void Awake()
    {
        agent = GetComponentInParent<NavMeshAgent>();
        originalScaleX = Mathf.Abs(transform.localScale.x);
    }

    private void OnEnable()
    {
        if (agent != null)
            previousPosition = agent.transform.position;
    }

    private void LateUpdate()
    {
        if (agent == null)
            return;

        Vector3 currentPosition = agent.transform.position;
        Vector3 movement = currentPosition - previousPosition;

        previousPosition = currentPosition;

        if (PauseManager.IsPaused)
            return;

        Vector3 newScale = transform.localScale;

        // Original vampire artwork faces left.
        if (movement.x > 0.0001f)
        {
            newScale.x = -originalScaleX;
        }
        else if (movement.x < -0.0001f)
        {
            newScale.x = originalScaleX;
        }

        transform.localScale = newScale;
    }
}