using UnityEngine;
using TMPro;
using Random = UnityEngine.Random;

public class RollButtonHandler : MonoBehaviour
{
    [Header("UI References")]
    public TMP_Text diceResultText;

    public void RollDice()
    {
        int diceResult = Random.Range(1, 7); // 1–6
        if (diceResultText != null)
        {
            diceResultText.text = "Dice Result: " + diceResult;
        }

        // Gameplay logic will be added here later
    }
}
        