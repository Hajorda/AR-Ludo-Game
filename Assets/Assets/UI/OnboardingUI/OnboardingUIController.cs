using UnityEngine;
using UnityEngine.UIElements;
using System.Collections.Generic;

public class OnboardingController : MonoBehaviour
{
    private Label _title, _desc, _icon;
    private Button _nextBtn;
    private int _currentStep = 0;

    private string[] _titles = { "Summon the Board", "Command Heroes", "Celestial Duels" };
    private string[] _descs = { 
        "Scan the flat ground of the TEDU Garden to anchor the magical arena.", 
        "Roll the Arcane Dice to move your Knight, Wizard, or Ranger avatars.", 
        "Land on an enemy to trigger a 3D duel! Tap fast to banish them back to base." 
    };
    private string[] _icons = { "view_in_ar", "casino", "swords" };

    void OnEnable()
    {
        var root = GetComponent<UIDocument>().rootVisualElement;
        _title = root.Q<Label>("StepTitle");
        _desc = root.Q<Label>("StepDesc");
        _icon = root.Q<Label>("StepIcon");
        _nextBtn = root.Q<Button>("NextBtn");

        _nextBtn.clicked += NextStep;
    }

    void NextStep()
    {
        _currentStep++;
        if (_currentStep < _titles.Length)
        {
            _title.text = _titles[_currentStep];
            _desc.text = _descs[_currentStep];
            _icon.text = _icons[_currentStep];
        }
        else
        {
            // End of tutorial - Load Main Menu or AR Scene
            gameObject.SetActive(false);
        }
    }
}