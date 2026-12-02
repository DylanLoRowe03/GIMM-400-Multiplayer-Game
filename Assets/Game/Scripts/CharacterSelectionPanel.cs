
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CharacterSelectionPanel : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private TMP_Text playerNumber;
    [SerializeField] private Image characterPortrait;
    [SerializeField] private TMP_Text characterName;
    [SerializeField] private TMP_Text abilityDescription;
    [SerializeField] private TMP_Text readyStatus;
    [SerializeField] private TMP_Text leftArrow;
    [SerializeField] private TMP_Text rightArrow;

    public void SetWaiting(int playerIndex)
    {
        playerNumber.text = "PLAYER " + (playerIndex + 1);

        characterPortrait.enabled = false;
        characterName.text = "";
        abilityDescription.text = "";

        leftArrow.enabled = false;
        rightArrow.enabled = false;

        readyStatus.text = "Press to Join";
        readyStatus.color = Color.white;
    }

    public void SetCharacter(
        Sprite portrait,
        string name,
        string description)
    {
        characterPortrait.enabled = true;
        characterPortrait.sprite = portrait;

        characterName.text = name;
        abilityDescription.text = description;

        SetReady(false);
    }

    public void SetReady(bool isReady)
    {
        leftArrow.enabled = !isReady;
        rightArrow.enabled = !isReady;

        if (isReady)
        {
            readyStatus.text = "READY";
            readyStatus.color = Color.green;
        }
        else
        {
            readyStatus.text = "E / A to Confirm";
            readyStatus.color = Color.white;
        }
    }
}

