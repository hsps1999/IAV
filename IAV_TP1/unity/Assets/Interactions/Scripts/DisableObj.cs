using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DisableObj : MonoBehaviour
{
    [SerializeField] GameObject[] gos;
    // Start is called before the first frame update
    public void DisableGO()
    {
        if (gos != null)
        {
            foreach (GameObject go in gos)
                go.SetActive(false);
        }
    }
}
