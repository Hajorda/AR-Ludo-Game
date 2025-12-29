using UnityEngine;
using UnityEngine.UIElements;

public class SettingsController : MonoBehaviour
{
    private VisualElement _audioContent;
    private VisualElement _arContent;

    private Button _audioTabBtn;
    private Button _arTabBtn;

    void OnEnable()
    {
        var root = GetComponent<UIDocument>().rootVisualElement;

        // Content Containers
        _audioContent = root.Q<VisualElement>("AudioContent");
        _arContent = root.Q<VisualElement>("ARContent");

        // Buttons
        _audioTabBtn = root.Q<Button>("AudioTab");
        _arTabBtn = root.Q<Button>("ARTab");

        // Events
        _audioTabBtn.clicked += () => SwitchTab(true);
        _arTabBtn.clicked += () => SwitchTab(false);
    }

    void SwitchTab(bool isAudio)
    {
        // Toggle Visibility
        _audioContent.style.display = isAudio ? DisplayStyle.Flex : DisplayStyle.None;
        _arContent.style.display = isAudio ? DisplayStyle.None : DisplayStyle.Flex;

        // Update Button Styles
        if (isAudio)
        {
            _audioTabBtn.AddToClassList("tab-active");
            _arTabBtn.RemoveFromClassList("tab-active");
        }
        else
        {
            _arTabBtn.AddToClassList("tab-active");
            _audioTabBtn.RemoveFromClassList("tab-active");
        }
    }
}