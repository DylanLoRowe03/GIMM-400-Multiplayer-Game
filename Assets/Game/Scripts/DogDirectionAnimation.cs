using UnityEngine;
using UnityEngine.AI;

public class DogDirectionalAnimation : MonoBehaviour
{
    private NavMeshAgent agent;
    private Animator animator;
    private SpriteRenderer spriteRenderer;

    private Vector3 originalScale;
    private Vector3 previousPosition;

    private void Awake()
    {
        agent = GetComponentInParent<NavMeshAgent>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        originalScale = transform.localScale;
        originalScale.x = Mathf.Abs(originalScale.x);

        spriteRenderer.flipX = false;
    }

    private void OnEnable()
    {
        if (agent != null)
        {
            previousPosition = agent.transform.position;
        }
    }

    private void LateUpdate()
    {
        if (agent == null || animator == null)
            return;

        Vector3 currentPosition = agent.transform.position;

        Vector3 movementDirection =
            currentPosition - previousPosition;

        previousPosition = currentPosition;

        if (PauseManager.IsPaused)
            return;

        movementDirection.y = 0f;

        bool isMoving =
            movementDirection.sqrMagnitude > 0.000001f;

        animator.SetBool("IsMoving", isMoving);
        animator.speed = 1f;

        if (!isMoving)
            return;

        Vector3 newScale = transform.localScale;

        // Original dog artwork faces left.
        if (movementDirection.x > 0.0001f)
        {
            newScale.x = -originalScale.x;
        }
        else if (movementDirection.x < -0.0001f)
        {
            newScale.x = originalScale.x;
        }

        transform.localScale = newScale;
    }
}