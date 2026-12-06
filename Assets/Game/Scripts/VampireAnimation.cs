using UnityEngine;
using UnityEngine.AI;

public class VampireAnimation : MonoBehaviour
{
    [Header("Animation Settings")]
    [SerializeField] private float movementThreshold = 0.1f;

    private EnemyAI enemyAI;
    private NavMeshAgent agent;
    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private Camera mainCamera;

    private void Awake()
    {
        enemyAI = GetComponentInParent<EnemyAI>();
        agent = GetComponentInParent<NavMeshAgent>();

        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        mainCamera = Camera.main;
    }

    private void Update()
    {
        if (PauseManager.IsPaused)
            return;

        if (enemyAI == null ||
            animator == null ||
            spriteRenderer == null)
        {
            return;
        }

        // Synchronize animation with the actual stun state.
        animator.SetBool("IsStunned", enemyAI.IsStunned);

        // Preserve facing direction while stunned.
        if (enemyAI.IsStunned)
            return;

        if (agent == null ||
            !agent.isOnNavMesh ||
            mainCamera == null)
        {
            return;
        }

        // Determine movement relative to the camera.
        Vector3 cameraRight = mainCamera.transform.right;

        cameraRight.y = 0f;
        cameraRight.Normalize();

        float horizontalMovement = Vector3.Dot(
            agent.velocity,
            cameraRight
        );

        // Original vampire artwork faces LEFT.
        if (horizontalMovement > movementThreshold)
        {
            spriteRenderer.flipX = true;
        }
        else if (horizontalMovement < -movementThreshold)
        {
            spriteRenderer.flipX = false;
        }
    }
}