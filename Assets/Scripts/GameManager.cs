using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using FMODUnity;

public enum AudioCondition { Static, HealthDriven, ScoreDriven, FullDynamic } 

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Game State")]
    public int score = 0;
    public float maxScore = 5000f;


    [Header("Experiment Settings")]
    [Tooltip("This is automatically set by the URL in WebGL builds.")]
    public AudioCondition currentCondition; 

    [Header("References")]
    public GameObject gameOverPanel;

    public FMODUnity.EventReference musicEvent;

    private FMOD.Studio.EventInstance musicEventInstance;

    private DebugUIManager debugUIManager;
    private PlayerHealthController playerHealth;
    
    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);



        #if !UNITY_EDITOR && UNITY_WEBGL
            string url = Application.absoluteURL;


            if (url.Contains("?v=")) 
            {
                if (url.Contains("v=1")) currentCondition = AudioCondition.Static;
                else if (url.Contains("v=2")) currentCondition = AudioCondition.HealthDriven;
                else if (url.Contains("v=3")) currentCondition = AudioCondition.ScoreDriven;
                else currentCondition = AudioCondition.FullDynamic;
            }

        #endif
        Debug.Log("Game Started with Audio Condition: " + currentCondition);
    }

    void Start()
    {

        debugUIManager = FindObjectOfType<DebugUIManager>();
        playerHealth = FindObjectOfType<PlayerHealthController>();


        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        Time.timeScale = 0f; 
    }

    void Update()
    {
        if (Time.timeScale > 0f)
        {
            score = (int)(Time.timeSinceLevelLoad * 80);
            UpdateGameState();
        }
    }


    public void StartGame()
    {
        Time.timeScale = 1f;

        if (!musicEvent.IsNull) 
        {
            musicEventInstance = FMODUnity.RuntimeManager.CreateInstance(musicEvent);
            musicEventInstance.start();
            Debug.Log("Music Event Instance created and started by GameManager.");
        }
        else
        {
            Debug.LogError("Music Event is not assigned in the GameManager Inspector!");
        }

        UpdateGameState(); 
    }


    public void AddScore(int amount)
    {

    }

    public void UpdateGameState()
    {
        if (playerHealth == null) playerHealth = FindObjectOfType<PlayerHealthController>();
        if (playerHealth == null) return;
        
        float currentHealth = playerHealth.currentHealth;


        if (musicEventInstance.isValid())
        {
            switch (currentCondition)
            {
                case AudioCondition.Static:

                    musicEventInstance.setParameterByName("PlayerHealth", 100f);
                    musicEventInstance.setParameterByName("Score", 0f);
                    break;
                case AudioCondition.HealthDriven:

                    musicEventInstance.setParameterByName("PlayerHealth", currentHealth);
                    musicEventInstance.setParameterByName("Score", 0f);
                    break;
                case AudioCondition.ScoreDriven:

                    musicEventInstance.setParameterByName("PlayerHealth", 100f);
                    musicEventInstance.setParameterByName("Score", score);
                    break;
                case AudioCondition.FullDynamic:

                    musicEventInstance.setParameterByName("PlayerHealth", currentHealth);
                    musicEventInstance.setParameterByName("Score", score);
                    break;
            }
        }

        if(debugUIManager != null)
        {

            float volume = MapValue(currentHealth, 100, 0, -15.0f, 6.0f);
            float distortion = currentHealth < 30f ? MapValue(currentHealth, 30, 0, 0f, 0.25f) : 0f;
            float lowpass = currentHealth < 40f ? MapValue(currentHealth, 40, 0, 22000f, 800f) : 22000f;
            float compThreshold = MapValue(currentHealth, 100, 0, -10.0f, -30.0f);
            float compRatio = MapValue(currentHealth, 100, 0, 1.5f, 10.0f);
            float scoreNormalized = score / maxScore;

            debugUIManager.UpdateAllDebugUI(currentHealth, score, volume, distortion, lowpass, compThreshold, compRatio, scoreNormalized);
        }
    }

    public void EndGame()
    {
        if (gameOverPanel != null) gameOverPanel.SetActive(true);
        Time.timeScale = 0f;
        

        if (musicEventInstance.isValid())
        {
            musicEventInstance.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
            musicEventInstance.release();
        }
    }


    void OnDestroy()
    {
        if (musicEventInstance.isValid())
        {
            musicEventInstance.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
            musicEventInstance.release();
        }
    }


    private float MapValue(float value, float inMax, float inMin, float outMin, float outMax)
    {
        value = Mathf.Clamp(value, inMin, inMax);
        float normalizedPosition = (value - inMin) / (inMax - inMin);
        return Mathf.Lerp(outMin, outMax, 1 - normalizedPosition);
    }
}
