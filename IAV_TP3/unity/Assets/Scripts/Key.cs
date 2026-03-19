using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Key : MonoBehaviour
{
    [SerializeField] GameObject key;
    [SerializeField] string keyName;
    [SerializeField] int keyNumber;

    public int GetNumber()
    {
        return keyNumber;
    }
}
