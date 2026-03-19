using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Video;

public class TVCtrl : MonoBehaviour
{
    public Material mat;
    public MeshRenderer mr;
    public VideoPlayer vp;

    public void TVOn()
    {
        mr.GetComponent<Renderer>().material = mat;
        vp.Play();
    }
}
