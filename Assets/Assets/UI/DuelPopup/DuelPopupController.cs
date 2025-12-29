using UnityEngine;
using UnityEngine.UIElements;

public class DuelPopupController : MonoBehaviour
{
    private VisualElement _root;
    private Button _enterBtn;

    void OnEnable()
    {
        _root = GetComponent<UIDocument>().rootVisualElement;
        _enterBtn = _root.Q<Button>("EnterArenaBtn");

        _enterBtn.clicked += () => StartCoroutine(TransitionToDuel());

        // Hide by default until a duel is triggered
        _root.style.display = DisplayStyle.None;
    }

    public void ShowDuel(string playerName, string opponentName)
    {
        _root.Q<Label>("PlayerName").text = playerName;
        _root.Q<Label>("OpponentName").text = opponentName;
        _root.style.display = DisplayStyle.Flex;
    }

    System.Collections.IEnumerator TransitionToDuel()
    {
        // Add a simple scale-down animation
        _root.style.opacity = 0;
        yield return new WaitForSeconds(0.5f);
        _root.style.display = DisplayStyle.None;

        // Trigger the mini-game logic here
        Debug.Log("Duel Started!");
    }
}