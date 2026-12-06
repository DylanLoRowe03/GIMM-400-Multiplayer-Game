using UnityEngine;
using UnityEngine.InputSystem;

public class CharacterAnimation : MonoBehaviour
{
    [Header("Animation Settings")]
    [SerializeField] private float movementThreshold = 0.1f;

    [Header("Matches Animation")]
    [SerializeField] private Animator matchesAnimator;

    private PlayerInput playerInput;
    private InputAction moveAction;
    private MatchesAbility matchesAbility;

    private SpriteRenderer[] spriteRenderers;
    private Animator[] animators;

    private bool facingLeft;

    private void Awake()
    {
        playerInput = GetComponentInParent<PlayerInput>();
        moveAction = playerInput.actions["Move"];

        matchesAbility = GetComponentInParent<MatchesAbility>();

        spriteRenderers =
            GetComponentsInChildren<SpriteRenderer>(true);

        animators =
            GetComponentsInChildren<Animator>(true);
    }

    private void Update()
    {
        if (PauseManager.IsPaused)
            return;

        Vector2 input = moveAction.ReadValue<Vector2>();

        bool isMoving =
            input.sqrMagnitude >
            movementThreshold * movementThreshold;

        // Determine horizontal facing direction.
        if (input.x > movementThreshold)
        {
            facingLeft = false;
        }
        else if (input.x < -movementThreshold)
        {
            facingLeft = true;
        }

        // Flip the artwork without rotating the player.
        foreach (SpriteRenderer sprite in spriteRenderers)
        {
            sprite.flipX = facingLeft;
        }

        // Play walking animations only while moving.
        foreach (Animator animator in animators)
        {
            if (animator.isActiveAndEnabled)
            {
                animator.speed = isMoving ? 1f : 0f;
            }
        }

        // Synchronize Matches artwork with the ability.
        UpdateMatchesAnimation();
    }

    private void UpdateMatchesAnimation()
    {
        if (matchesAnimator == null ||
            matchesAbility == null ||
            !matchesAnimator.isActiveAndEnabled)
        {
            return;
        }

        bool isBurning = matchesAbility.IsBurning;

        // Only update when the burning state changes.
        if (matchesAnimator.GetBool("IsLit") != isBurning)
        {
            matchesAnimator.SetBool("IsLit", isBurning);

            // Preserve the current walking pose.
            float currentTime =
                matchesAnimator
                .GetCurrentAnimatorStateInfo(0)
                .normalizedTime % 1f;

            string targetState = isBurning
                ? "Matches_WalkSide_Lit"
                : "Matches_WalkSide_Unlit";

            // Switch immediately, even when standing still.
            matchesAnimator.Play(
                targetState,
                0,
                currentTime
            );

            matchesAnimator.Update(0f);
        }
    }
}