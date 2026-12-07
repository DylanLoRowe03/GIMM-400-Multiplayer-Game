using UnityEngine;
using UnityEngine.UI;

public class PlayerLightUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private Image lightMeterFill;
    [SerializeField] private Image lightMeterBorder;

    [Header("Character Borders")]
    [SerializeField] private Sprite headlightBorder;
    [SerializeField] private Sprite matchesBorder;
    [SerializeField] private Sprite flashCameraBorder;
    [SerializeField] private Sprite lanternBorder;

    [Header("Character Colors")]
    [SerializeField] private Color headlightColor;
    [SerializeField] private Color matchesColor;
    [SerializeField] private Color flashCameraColor;
    [SerializeField] private Color lanternColor;

    private PlayerLightResource playerLightResource;
    private PlayerCharacter playerCharacter;

    public void SetPlayer(PlayerLightResource resource)
    {
        playerLightResource = resource;
        playerCharacter = resource.GetComponent<PlayerCharacter>();

        UpdateAppearance();
        UpdateMeter();
    }

    private void Update()
    {
        if (playerLightResource != null)
        {
            UpdateAppearance();
            UpdateMeter();
        }
    }

    private void UpdateAppearance()
    {
        if (playerCharacter == null) return;

        switch (playerCharacter.SelectedCharacter)
        {
            case PlayerCharacter.CharacterType.Headlamp:
                lightMeterBorder.sprite = headlightBorder;
                lightMeterFill.color = headlightColor;
                break;

            case PlayerCharacter.CharacterType.Matches:
                lightMeterBorder.sprite = matchesBorder;
                lightMeterFill.color = matchesColor;
                break;

            case PlayerCharacter.CharacterType.FlashCamera:
                lightMeterBorder.sprite = flashCameraBorder;
                lightMeterFill.color = flashCameraColor;
                break;

            case PlayerCharacter.CharacterType.Lantern:
                lightMeterBorder.sprite = lanternBorder;
                lightMeterFill.color = lanternColor;
                break;
        }
    }

    private void UpdateMeter()
    {
        lightMeterFill.fillAmount =
            playerLightResource.ResourcePercent;
    }
}