using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.XR.ARFoundation;

public class ARCalibrationController : MonoBehaviour
{
    public ARPlaneManager planeManager;
    private VisualElement _progressBar;
    private Label _progressText;
    private Button _confirmBtn;

    void OnEnable()
    {
        var root = GetComponent<UIDocument>().rootVisualElement;
        _progressBar = root.Q<VisualElement>("ProgressBar");
        _progressText = root.Q<Label>("ProgressText");
        _confirmBtn = root.Q<Button>("ConfirmBtn");
    }

    void Update()
    {
        // Simple logic: increase progress based on how many planes are found
        int planeCount = 0;
        foreach (var plane in planeManager.trackables) { planeCount++; }

        float progress = Mathf.Clamp((planeCount / 5f) * 100f, 0, 100f);
        _progressBar.style.width = Length.Percent(progress);
        _progressText.text = $"{(int)progress}%";

        if (progress >= 100f)
        {
            _confirmBtn.style.backgroundColor = new Color(0.95f, 0.75f, 0.14f, 1f); // Solid Gold
            _confirmBtn.style.color = Color.black;
            _confirmBtn.SetEnabled(true);
        }
    }
}