using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class CheckPointCtrl : MonoBehaviour
{

    public StoryElement story;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            story.TriggerDialogue();
            this.GetComponent<BoxCollider>().enabled = false;
        }
    }
}
