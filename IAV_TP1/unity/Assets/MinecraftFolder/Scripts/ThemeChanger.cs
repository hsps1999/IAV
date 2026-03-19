using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class ThemeChanger : MonoBehaviour
{
    public Material daySkybox; // Day skybox material
    public Material nightSkybox; // Night skybox material

    public void ChangeToDay()
    {
        PlayerPrefs.SetString("SkyboxOption", "day"); // Define como dia "day"
        //SceneManager.LoadScene("Game"); 
    }

    public void ChangeToNight()
    {
        PlayerPrefs.SetString("SkyboxOption", "night"); // Define como noite "night"
        //SceneManager.LoadScene("Game");
    }
}
