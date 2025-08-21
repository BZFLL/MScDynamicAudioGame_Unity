using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class DebugUIManager : MonoBehaviour
{
    [System.Serializable]
    public class ParameterDisplay
    {
        public Image bar;
        public TextMeshProUGUI valueText;
    }

    [Header("Game State UI")]
    public Slider healthSlider;
    public TextMeshProUGUI scoreText;

    [Header("Parameter Visualization")]
    public ParameterDisplay volumeDisplay;
    public ParameterDisplay distortionDisplay;
    public ParameterDisplay lowpassDisplay;
    public ParameterDisplay compressorDisplay;
    public ParameterDisplay scoreDisplay;
    public ParameterDisplay healthDisplay;



    public void UpdateAllDebugUI(float health, int score, 
                                float volumeDb, float distortionLevel, 
                                float lowpassFreq, float compThreshold, float compRatio,
                                float scoreNormalized)
    {

        if (healthDisplay.bar != null) healthDisplay.bar.fillAmount = health / 100f;
        if (healthDisplay.valueText != null) healthDisplay.valueText.text = $"{health:F0} / 100";


        if (scoreText != null) scoreText.text = $"Score: {score}";
        if (scoreDisplay.bar != null) scoreDisplay.bar.fillAmount = scoreNormalized;
        if (scoreDisplay.valueText != null) scoreDisplay.valueText.text = $"{score}";


        if (volumeDisplay.bar != null) volumeDisplay.bar.fillAmount = Normalize(volumeDb, -15f, 6f);
        if (volumeDisplay.valueText != null) volumeDisplay.valueText.text = $"{volumeDb:F1} dB";

        if (distortionDisplay.bar != null) distortionDisplay.bar.fillAmount = distortionLevel;
        if (distortionDisplay.valueText != null) distortionDisplay.valueText.text = $"{distortionLevel:P0}";

        if (lowpassDisplay.bar != null) lowpassDisplay.bar.fillAmount = 1 - Normalize(lowpassFreq, 800f, 22000f);
        if (lowpassDisplay.valueText != null) lowpassDisplay.valueText.text = $"{lowpassFreq:F0} Hz";

        if (compressorDisplay.bar != null) compressorDisplay.bar.fillAmount = Normalize(compRatio, 1.5f, 10f);
        if (compressorDisplay.valueText != null) compressorDisplay.valueText.text = $"{compRatio:F1}:1";
    }

    private float Normalize(float value, float min, float max)
    {
        if (max - min == 0) return 0;
        return Mathf.Clamp01((value - min) / (max - min));
    }
}