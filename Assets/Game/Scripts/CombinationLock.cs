using UnityEngine;
using TMPro;

public class CombinationLock : MonoBehaviour
{
    [Header("Puzzle Settings")]
    [SerializeField] private FlashRevealObject flashReveal;
    [SerializeField] private UVRevealObject uvClue;

    [SerializeField] private int[] correctCombination = { 0, 1, 2 };

    [Header("Temporary Visuals")]
    [SerializeField] private TMP_Text[] symbolDisplays;

    [Header("Future Sprite Visuals")]
    [SerializeField] private SpriteRenderer[] symbolRenderers;
    [SerializeField] private Sprite[] symbolSprites;

    private int[] currentCombination = { 0, 0, 0 };
    private string[] symbolNames = { "A", "B", "C" };

    public bool IsSolved { get; private set; }

    public bool CanInteract =>
        !IsSolved && flashReveal.IsRevealed;

    private void Start()
    {
        UpdateVisuals();
    }

    public void CycleSymbol(int index)
    {
        if (!CanInteract)
            return;

        if (index < 0 || index >= currentCombination.Length)
            return;

        currentCombination[index] =
            (currentCombination[index] + 1) % symbolNames.Length;

        UpdateVisuals();
        CheckCombination();
    }

    private void UpdateVisuals()
    {
        for (int i = 0; i < currentCombination.Length; i++)
        {
            int symbol = currentCombination[i];

            if (i < symbolDisplays.Length &&
                symbolDisplays[i] != null)
            {
                symbolDisplays[i].text = symbolNames[symbol];
            }

            if (i < symbolRenderers.Length &&
                symbolRenderers[i] != null &&
                symbol < symbolSprites.Length)
            {
                symbolRenderers[i].sprite = symbolSprites[symbol];
            }
        }
    }

    private void CheckCombination()
    {
        if (!uvClue.HasBeenRevealed)
            return;

        for (int i = 0; i < currentCombination.Length; i++)
        {
            if (currentCombination[i] != correctCombination[i])
                return;
        }

        IsSolved = true;

        Debug.Log("Combination lock solved!");
    }
}