using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerCharacter : MonoBehaviour
{
    public enum CharacterType
    {
        Headlamp,
        Matches,
        FlashCamera,
        Lantern
    }

    [Header("Temporary Character Selection")]
    [SerializeField]
    private CharacterType selectedCharacter = CharacterType.Headlamp;

    [Header("Character Visuals")]
    [SerializeField] private GameObject headlightVisual;
    [SerializeField] private GameObject matchesVisual;
    [SerializeField] private GameObject flashCameraVisual;
    [SerializeField] private GameObject lanternVisual;

    public CharacterType SelectedCharacter => selectedCharacter;

    private HeadlampAbility headlampAbility;
    private HeadlampRevive headlampRevive;
    private HeadlampCarry headlampCarry;
    private MatchesAbility matchesAbility;
    private FlashCameraAbility flashCameraAbility;
    private LanternAbility lanternAbility;

    private PlayerPuzzleInteraction puzzleInteraction;

    private void Awake()
    {
        headlampAbility = GetComponent<HeadlampAbility>();
        headlampRevive = GetComponent<HeadlampRevive>();
        headlampCarry = GetComponent<HeadlampCarry>();
        matchesAbility = GetComponent<MatchesAbility>();
        flashCameraAbility = GetComponent<FlashCameraAbility>();
        lanternAbility = GetComponent<LanternAbility>();

        puzzleInteraction = GetComponent<PlayerPuzzleInteraction>();
    }

    private void Start()
    {
        ApplyCharacter();
    }

    public void SetCharacter(CharacterType character)
    {
        selectedCharacter = character;
        ApplyCharacter();
    }

    public void ReleaseHeldAbilities()
    {
        if (flashCameraAbility != null &&
            flashCameraAbility.isActiveAndEnabled)
        {
            flashCameraAbility.StopUV();
        }
    }

    private void ApplyCharacter()
    {
        bool isHeadlamp =
            selectedCharacter == CharacterType.Headlamp;

        bool isMatches =
            selectedCharacter == CharacterType.Matches;

        bool isFlashCamera =
            selectedCharacter == CharacterType.FlashCamera;

        bool isLantern =
            selectedCharacter == CharacterType.Lantern;

        // Enable character abilities.
        if (headlampAbility != null)
            headlampAbility.enabled = isHeadlamp;

        // Reviving is permanently disabled.
        if (headlampRevive != null)
            headlampRevive.enabled = false;

        if (headlampCarry != null)
            headlampCarry.enabled = isHeadlamp;

        if (matchesAbility != null)
            matchesAbility.enabled = isMatches;

        if (flashCameraAbility != null)
            flashCameraAbility.enabled = isFlashCamera;

        if (lanternAbility != null)
            lanternAbility.enabled = isLantern;

        // Enable the correct character artwork.
        if (headlightVisual != null)
            headlightVisual.SetActive(isHeadlamp);

        if (matchesVisual != null)
            matchesVisual.SetActive(isMatches);

        if (flashCameraVisual != null)
            flashCameraVisual.SetActive(isFlashCamera);

        if (lanternVisual != null)
            lanternVisual.SetActive(isLantern);
    }

    public void OnPrimaryAbility(InputValue value)
    {
        if (PauseManager.IsPaused)
            return;

        if (!value.isPressed)
            return;

        if (selectedCharacter == CharacterType.Headlamp &&
            headlampAbility != null &&
            headlampAbility.isActiveAndEnabled)
        {
            headlampAbility.ToggleHeadlamp();
        }

        if (selectedCharacter == CharacterType.Matches &&
            matchesAbility != null &&
            matchesAbility.isActiveAndEnabled)
        {
            matchesAbility.StrikeMatch();
        }

        if (selectedCharacter == CharacterType.FlashCamera &&
            flashCameraAbility != null &&
            flashCameraAbility.isActiveAndEnabled)
        {
            flashCameraAbility.TakePhoto();
        }

        if (selectedCharacter == CharacterType.Lantern &&
            lanternAbility != null &&
            lanternAbility.isActiveAndEnabled)
        {
            lanternAbility.ToggleLarge();
        }
    }

    public void OnSecondaryAbility(InputValue value)
    {
        if (PauseManager.IsPaused)
            return;

        if (selectedCharacter == CharacterType.FlashCamera &&
            flashCameraAbility != null &&
            flashCameraAbility.isActiveAndEnabled)
        {
            if (value.isPressed)
                flashCameraAbility.StartUV();
            else
                flashCameraAbility.StopUV();

            return;
        }

        if (!value.isPressed)
            return;

        if (selectedCharacter == CharacterType.Matches &&
            matchesAbility != null &&
            matchesAbility.isActiveAndEnabled)
        {
            matchesAbility.TryAttackVampire();
        }

        if (selectedCharacter == CharacterType.Lantern &&
            lanternAbility != null &&
            lanternAbility.isActiveAndEnabled)
        {
            lanternAbility.ToggleSmall();
        }
    }

    public void OnInteract(InputValue value)
    {
        if (PauseManager.IsPaused)
            return;

        if (!value.isPressed)
            return;

        // All characters can interact with puzzles.
        if (puzzleInteraction != null &&
            puzzleInteraction.isActiveAndEnabled &&
            puzzleInteraction.TryInteract())
        {
            return;
        }

        // Character-specific interactions.
        if (selectedCharacter == CharacterType.Headlamp)
        {
            if (headlampCarry != null &&
                headlampCarry.isActiveAndEnabled)
            {
                headlampCarry.TryCarry();
            }
        }
        else if (selectedCharacter == CharacterType.Matches)
        {
            if (matchesAbility != null &&
                matchesAbility.isActiveAndEnabled)
            {
                matchesAbility.TryIgnite();
            }
        }
    }
}