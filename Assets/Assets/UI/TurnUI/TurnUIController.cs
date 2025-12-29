using UnityEngine;
using UnityEngine.UIElements;
using System.Collections.Generic;

public class TurnUIController : MonoBehaviour
{
    private Label _timerLabel;
    private VisualElement _manaFill;
    private List<VisualElement> _apGems = new List<VisualElement>();
    private float _currentTime = 15f;

    void OnEnable()
    {
        var root = GetComponent<UIDocument>().rootVisualElement;
        _timerLabel = root.Q<Label>(null, "timer-pill");
        _manaFill = root.Q<VisualElement>("ManaFill");
        
        // Find all gems
        root.Query(null, "ap-gem").ForEach(gem => _apGems.Add(gem));
    }

    void Update()
    {
        if (_currentTime > 0)
        {
            _currentTime -= Time.deltaTime;
            _timerLabel.text = string.Format("00:{0:00}", Mathf.CeilToInt(_currentTime));
        }
    }

    public void UpdateAP(int currentAP)
    {
        for (int i = 0; i < _apGems.Count; i++)
        {
            if (i < currentAP) _apGems[i].AddToClassList("gem-active");
            else _apGems[i].RemoveFromClassList("gem-active");
        }
    }
}