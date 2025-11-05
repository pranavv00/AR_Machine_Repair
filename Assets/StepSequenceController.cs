using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

[System.Serializable]
public class StepData
{
    public string title;
    [TextArea]
    public string description;
}

public class StepSequenceController : MonoBehaviour
{
    [Header("UI References")]
    public TextMeshProUGUI instructionText;
    public Button nextButton;
    public Button prevButton;

    [Header("Steps Data")]
    public List<StepData> steps = new List<StepData>();

    private int currentIndex = 0;

    void Start()
    {
        // Ensure we start at the first step
        UpdateUI();

        // Add button listeners
        nextButton.onClick.AddListener(NextStep);
        prevButton.onClick.AddListener(PrevStep);
    }

    void NextStep()
    {
        if (currentIndex < steps.Count - 1)
        {
            currentIndex++;
            UpdateUI();
        }
    }

    void PrevStep()
    {
        if (currentIndex > 0)
        {
            currentIndex--;
            UpdateUI();
        }
    }

    void UpdateUI()
    {
        if (steps.Count == 0)
        {
            instructionText.text = "No steps added yet!";
            return;
        }

        var step = steps[currentIndex];
        instructionText.text = $"{step.title}\n\n{step.description}";

        // Enable/disable buttons based on position
        prevButton.interactable = currentIndex > 0;
        nextButton.interactable = currentIndex < steps.Count - 1;
    }
}
