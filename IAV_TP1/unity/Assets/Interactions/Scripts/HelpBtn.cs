using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HelpBtn : MonoBehaviour
{
    [SerializeField] GameObject helpPanel;
    private bool isActive;

    private void Start()
    {
        helpPanel.SetActive(false);
        isActive = false;
    }

    public void DisplayHelp()
    {
        if (isActive)
        {
            helpPanel.SetActive(false);
            isActive = false;
        }
        else
        {
            isActive = true;
            helpPanel.SetActive(true);
        }
    }


}
