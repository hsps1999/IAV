using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ThemeManager : MonoBehaviour
{
    public Material daySkybox; // Day skybox
    public Material nightSkybox; // Night skybox

    void Start()
    {
        string skyboxOption = PlayerPrefs.GetString("SkyboxOption", "day"); // Vai buscar a skybox definida ao PlayerPrefs
        if (skyboxOption == "day")
        {
            RenderSettings.skybox = daySkybox; // Define a skybox
        }
        else
        {
            RenderSettings.skybox = nightSkybox; 
        }
    }
}
