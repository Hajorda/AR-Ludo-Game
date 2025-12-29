using UnityEngine;
using UnityEngine.UIElements;
using System.Collections;

public class ARHUDController : MonoBehaviour
{
    private Label _dialogueLabel;
    private Button _rollBtn;

    void OnEnable()
    {
        var root = GetComponent<UIDocument>().rootVisualElement;

        _dialogueLabel = root.Q<Label>(null, "italic"); // Finds label with italic class
        _rollBtn = root.Q<Button>("RollBtn");

        _rollBtn.clicked += PerformDiceRoll;
    }

    void PerformDiceRoll()
    {
        int result = Random.Range(1, 7);
        UpdateKedusDialogue($"You rolled a {result}. " + (result == 6 ? "A lucky strike!" : "Continue, summoner."));

        // Add your Ludo logic here: MoveAvatar(result);
    }

    public void UpdateKedusDialogue(string message)
    {
        _dialogueLabel.text = $"\"{message}\"";
    }
}