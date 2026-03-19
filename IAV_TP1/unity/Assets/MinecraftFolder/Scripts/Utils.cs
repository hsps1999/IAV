using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Utils
{
    static float smooth      = 0.002f;
    static float smoothCave  = 5f * smooth;
    static int maxHeight     = 150;
    static int octaves       = 6;
    static float presistence = 0.7f;
    static float offset      = 1000f;

    public static int GenerateHeight(float x, float z)
    {
        return (int)Map(0, maxHeight, 0, 1, fBM(x*smooth,z*smooth,octaves,presistence));
    }

    public static int GenerateStoneHeight(float x, float z)
    {
        return (int)Map(0, maxHeight - 2, 0, 1, fBM(x * smooth, z * smooth, octaves-1, 1.1f*presistence));
    }

    static float Map(float newmin, float newmax, float orgmin, float orgmax, float val)
    {
        return Mathf.Lerp(newmin, newmax, Mathf.InverseLerp(orgmin, orgmax, val));
    }


    public static float fBM3D(float x, float y, float z, int octaves, float presistence)
    {
        float xy = fBM(x * smoothCave, y * smoothCave, octaves, presistence);
        float yx = fBM(y * smoothCave, x * smoothCave, octaves, presistence);
        float xz = fBM(x * smoothCave, z * smoothCave, octaves, presistence);
        float zx = fBM(z * smoothCave, x * smoothCave, octaves, presistence);
        float yz = fBM(y * smoothCave, z * smoothCave, octaves, presistence);
        float zy = fBM(z * smoothCave, y * smoothCave, octaves, presistence);

        return (xy + yx + xz + zx + yz + zy ) / 6;
    }

    
    static float fBM(float x, float z, int octaves, float presistence)
    {
        // x, y = smooth (suavidade do terreno)
        // octaves = componentes de frequência (detalhe – fragmentado ou áspero)
        // persistence = como as amplitudes das oitavas se relacionam entre si (amplitude das camadas fractais)
        float total = 0;
        float amplitude = 1;
        float frequency = 1;
        float maxValue = 0;
        for(int i=0; i < octaves; i++)
        {
            total += Mathf.PerlinNoise((x+offset)*frequency, (z+offset)*frequency)* amplitude;
            maxValue += amplitude;
            amplitude *= presistence;
            frequency *= 2;
            
        }
        return total / maxValue;
    }



}
