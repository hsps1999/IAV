using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class DialogManager : MonoBehaviour
{

    public TextMeshProUGUI nameText;
    public TextMeshProUGUI dialogueText;
    public GameObject dialoguePanel;

    public Queue<string> sentences;
    // Start is called before the first frame update
    void Start()
    {
        dialoguePanel.SetActive(false);
        sentences = new Queue<string>();
    }

    public void StartDialogue(Dialog dialogue)
    {
        nameText.text = dialogue.name;
        dialoguePanel.SetActive(true);
        sentences.Clear();

        foreach(string sentence in dialogue.sentences)
        {
            sentences.Enqueue(sentence);
        }

        DisplayNextSentence();
    }

    public void DisplayNextSentence()
    {
        if(sentences.Count == 0)
        {
            EndDialogue();
            return;
        }
        string sentence = sentences.Dequeue();
        dialogueText.text = sentence;
    }

    public void EndDialogue()
    {
        Debug.Log("End of Chat");
        dialoguePanel.SetActive(false);
    }
}
