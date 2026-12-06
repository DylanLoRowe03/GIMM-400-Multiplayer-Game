using UnityEngine;

public class CharacterDirectionalAnimation : MonoBehaviour
{
    private PlayerMovement movement;
    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private MatchesAbility matchesAbility;

    private bool hasIsLitParameter;
    private bool previousIsLit;
    private int previousFacing = -1;

    private void Awake()
    {
        movement = GetComponentInParent<PlayerMovement>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        matchesAbility = GetComponentInParent<MatchesAbility>();

        foreach (AnimatorControllerParameter parameter
                 in animator.parameters)
        {
            if (parameter.name == "IsLit" &&
                parameter.type == AnimatorControllerParameterType.Bool)
            {
                hasIsLitParameter = true;
            }
        }
    }

    private void Update()
    {
        if (movement == null || animator == null ||
            spriteRenderer == null)
            return;

        if (PauseManager.IsPaused)
            return;

        Vector2 direction = movement.FacingDirection;

        int facing;

        if (Mathf.Abs(direction.x) >= Mathf.Abs(direction.y))
        {
            // Side
            facing = 0;
            spriteRenderer.flipX = direction.x < 0f;
        }
        else if (direction.y < 0f)
        {
            // Front
            facing = 1;
            spriteRenderer.flipX = false;
        }
        else
        {
            // Back
            facing = 2;
            spriteRenderer.flipX = false;
        }

        animator.SetInteger("Direction", facing);

        bool stateChanged = facing != previousFacing;

        // Matches lit and unlit animations
        if (hasIsLitParameter && matchesAbility != null)
        {
            bool isLit = matchesAbility.IsBurning;

            animator.SetBool("IsLit", isLit);

            if (isLit != previousIsLit)
            {
                stateChanged = true;
            }

            previousIsLit = isLit;
        }

        // Allow animation transitions while stationary
        animator.speed = 1f;

        if (stateChanged && !movement.IsMoving)
        {
            animator.Update(0f);
        }

        // Freeze walking animation when stationary
        animator.speed = movement.IsMoving ? 1f : 0f;

        previousFacing = facing;
    }
}