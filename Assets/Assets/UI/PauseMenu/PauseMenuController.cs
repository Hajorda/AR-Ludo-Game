using UnityEngine;
using UnityEngine.UIElements;

public class PauseMenuController : MonoBehaviour
{
    private VisualElement _root;

    void OnEnable()
    {
        _root = GetComponent<UIDocument>().rootVisualElement;

        _root.Q<Button>("ResumeBtn").clicked += ResumeGame;
        _root.Q<Button>("ExitBtn").clicked += () => Application.Quit();

        // Start hidden
        _root.style.display = DisplayStyle.None;
    }

    public void TogglePause()
    {
        bool isPaused = _root.style.display == DisplayStyle.Flex;

        if (isPaused)
        {
            ResumeGame();
        }
        else
        {
            _root.style.display = DisplayStyle.Flex;
            Time.timeScale = 0f; // Freeze game logic and AR animations
        }
    }

    private void ResumeGame()
    {
        _root.style.display = DisplayStyle.None;
        Time.timeScale = 1f; // Resume everything
    }
}