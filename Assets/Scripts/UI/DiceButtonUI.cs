using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Handles dice roll UI interactions.
/// Sends roll requests to the GameManager
/// and displays the rolled value.
/// 
/// UI oluşturmuyor
/// Canvas vs. yok
/// (yapıldı diye biliyorum sadece işlevi burda var)
/// butona basilinca zar sonucunu text olarak gosteriyor?
/// </summary>

public class DiceButtonUI : MonoBehaviour
{
    [Header("UI References")]
    [Tooltip("Button used to roll the dice")]
    [SerializeField] private Button rollButton;

    [Tooltip("Text displaying dice value")]
    [SerializeField] private Text diceValueText;

    [Header("Game References")]
    [Tooltip("GameManager handling game flow")]
    [SerializeField] private GameManager gameManager;

    private void Awake()
    {
        if (rollButton == null)
        {
            Debug.LogError("Roll Button reference missing", this);
            return;
        }

        rollButton.onClick.AddListener(OnRollButtonClicked);
    }

    private void OnDestroy()
    {
        if (rollButton != null)
            rollButton.onClick.RemoveListener(OnRollButtonClicked);
    }

    private void OnRollButtonClicked()
    {
        if (gameManager == null)
        {
            Debug.LogError("GameManager reference missing", this);
            return;
        }

        gameManager.OnRollDiceRequested();
        UpdateDiceValue();
    }

    ///Updates the dice value text using the last rolled value.
    private void UpdateDiceValue()
    {
        if (diceValueText == null)
            return;

        Dice dice = FindObjectOfType<Dice>();
        ///UI script’inin Dice’a doğrudan bağlı değil
        ///Zar GameManager üzerinden atılıyor - UI sadece sonucu okuyor
        if (dice == null)
            return;

        diceValueText.text = dice.LastRoll.ToString();
    }
}
