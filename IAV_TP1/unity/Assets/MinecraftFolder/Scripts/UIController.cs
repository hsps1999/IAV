using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIController : MonoBehaviour
{
    public Slider _musicSlider;

    public void MusicVolume()
    {
        AudioManager.instance.MusicVolume(_musicSlider.value);
    }
}
