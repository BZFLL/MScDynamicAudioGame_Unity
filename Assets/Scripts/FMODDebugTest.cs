using UnityEngine;
using FMODUnity;

public class FMODDebugTest : MonoBehaviour
{
    void Start()
    {

        if (!RuntimeManager.IsInitialized)
        {
            Debug.LogError("FMOD is not initialized!");
            return;
        }
        
        Debug.Log("FMOD is initialized successfully!");
        

        if (!RuntimeManager.HaveMasterBanksLoaded)
        {
            Debug.LogWarning("Master Banks are not loaded yet!");
        }
        else
        {
            Debug.Log("Master Banks are loaded successfully!");
        }
        

        try
        {
            var masterBus = RuntimeManager.GetBus("bus:/");
            if (masterBus.isValid())
            {
                Debug.Log("Master Bus is valid and accessible!");
                

                masterBus.getVolume(out float volume, out float finalVolume);
                Debug.Log($"Master Bus Volume: {volume}, Final Volume: {finalVolume}");
            }
            else
            {
                Debug.LogError("Master Bus is not valid!");
            }
        }
        catch (BusNotFoundException)
        {
            Debug.LogError("Master Bus 'bus:/' not found!");
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Error accessing Master Bus: {e.Message}");
        }
    }
    
    void Update()
    {

        if (Input.GetKeyDown(KeyCode.F))
        {
            Debug.Log($"FMOD Initialized: {RuntimeManager.IsInitialized}");
            Debug.Log($"Master Banks Loaded: {RuntimeManager.HaveMasterBanksLoaded}");
            Debug.Log($"All Banks Loaded: {RuntimeManager.HaveAllBanksLoaded}");
        }
    }
} 