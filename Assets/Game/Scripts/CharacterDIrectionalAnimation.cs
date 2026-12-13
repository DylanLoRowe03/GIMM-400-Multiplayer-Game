using UnityEngine;

public class CharacterDirectionalAnimation : MonoBehaviour
{
    private PlayerMovement movement;
    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private MatchesAbility matchesAbility;

    private Vector3 originalScale;

    private bool hasIsLitParameter;
    private bool hasIsMovingParameter;

    private bool previousIsLit;
    private int previousFacing = -1;

    private void Awake()
    {
        movement = GetComponentInParent<PlayerMovement>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        matchesAbility = GetComponentInParent<MatchesAbility>();

        originalScale = transform.localScale;
        originalScale.x = Mathf.Abs(originalScale.x);

        spriteRenderer.flipX = false;

        foreach (AnimatorControllerParameter parameter in animator.parameters)
        {
            if (parameter.name == "IsLit" &&
                parameter.type == AnimatorControllerParameterType.Bool)
            {
                hasIsLitParameter = true;
            }

            if (parameter.name == "IsMoving" &&
                parameter.type == AnimatorControllerParameterType.Bool)
            {
                hasIsMovingParameter = true;
            }
        }
    }

    private void Update()
    {
        if (movement == null || animator == null || spriteRenderer == null)
            return;

        if (PauseManager.IsPaused)
            return;

        Vector2 direction = movement.FacingDirection;
        bool isMoving = movement.IsMoving;

        int facing;

        if (Mathf.Abs(direction.x) >= Mathf.Abs(direction.y))
        {
            facing = 0;
            FlipVisual(direction.x < 0f);
        }
        else if (direction.y < 0f)
        {
            facing = 1;
            FlipVisual(false);
        }
        else
        {
            facing = 2;
            FlipVisual(false);
        }

        animator.SetInteger("Direction", facing);

        bool stateChanged = facing != previousFacing;

        if (hasIsLitParameter && matchesAbility != null)
        {
            bool isLit = matchesAbility.IsBurning;

            animator.SetBool("IsLit", isLit);

            if (isLit != previousIsLit)
                stateChanged = true;

            previousIsLit = isLit;
        }

        if (hasIsMovingParameter)
        {
            // Characters with dedicated idle states.
            animator.SetBool("IsMoving", isMoving);
            animator.speed = 1f;
        }
        else
        {
            // Characters without dedicated idle states.
            animator.speed = 1f;

            if (stateChanged && !isMoving)
                animator.Update(0f);

            animator.speed = isMoving ? 1f : 0f;
        }

        previousFacing = facing;
    }

    private void FlipVisual(bool faceLeft)
    {
        Vector3 newScale = originalScale;

        newScale.x = faceLeft
            ? -originalScale.x
            : originalScale.x;

        transform.localScale = newScale;
    }
}