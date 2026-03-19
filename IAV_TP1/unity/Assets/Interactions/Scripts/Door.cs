using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Door : MonoBehaviour
{
    public bool isOpen = false;
    public Animator openandclose;


    public void ToggleDoor()
    {
		isOpen = !isOpen;
		if (isOpen)
		{
			OpenDoor();
		}
		else
		{
			CloseDoor();
		}
	}

	public void OpenDoor()
    {
		StartCoroutine(opening());
		Debug.Log("OPEN");
	}

	public void CloseDoor()
	{
		StartCoroutine(closing());
		Debug.Log("CLOSE");
	}

	IEnumerator opening()
	{
		print("you are opening the door");
		openandclose.Play("Opening");
		isOpen = true;
		yield return new WaitForSeconds(.5f);
	}

	IEnumerator closing()
	{
		print("you are closing the door");
		openandclose.Play("Closing");
		isOpen = false;
		yield return new WaitForSeconds(.5f);
	}
}
