using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LevelLoaderStart : MonoBehaviour
{
    public Animator anim;
    public GameObject canvas;
    public Canvas mainCanvas;

    // Start is called before the first frame update
    void Start()
    {
        // exitTimeParameterHash = Animator.StringToHash("Exit Time");
        mainCanvas.enabled = true;
        Destroy(canvas);
        Cursor.lockState = CursorLockMode.Confined;
    }
}
