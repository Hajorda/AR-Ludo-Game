using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.SceneManagement;

public class CreditsController : MonoBehaviour
{
    void OnEnable()
    {
        var root = GetComponent<UIDocument>().rootVisualElement;
        var backBtn = root.Q<Button>("BackBtn");

        backBtn.clicked += () => {
            // If the main menu is in the same scene, just hide this UIDocument
            // If it's a different scene, use:
            // SceneManager.LoadScene("MainMenuScene");
            this.gameObject.SetActive(false);
        };
    }
}