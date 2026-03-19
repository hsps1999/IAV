using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioSpectrum : MonoBehaviour
{
    public AudioSource audioSource;
    public GameObject cubePrefab;
    public int numCubes = 16;
    public float radius = 5f;
    public float maxScale = 10f;
    public float updateSpeed = 0.1f;

    public Color startColor = Color.blue;
    public Color endColor = Color.red;

    public int frequencyRangeMin = 4000; // Minimum frequency range (in Hz)
    public int frequencyRangeMax = 20000; // Maximum frequency range (in Hz)

    private float[] spectrumData;
    private GameObject[] cubes;

    private void Start()
    {
        // Initialize spectrum data array
        spectrumData = new float[64];

        // Create cubes
        cubes = new GameObject[numCubes];
        for (int i = 0; i < numCubes; i++)
        {
            float angle = i * 2f * Mathf.PI / numCubes;
            Vector3 position = transform.position + new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * radius;

            GameObject cube = Instantiate(cubePrefab, position, Quaternion.identity);
            cube.transform.localScale = Vector3.one;
            cube.transform.parent = transform;
            cubes[i] = cube;
        }
    }

    private void Update()
    {
        // Check if the audio source has stopped playing
        if (!audioSource.isPlaying)
        {
            foreach (GameObject cube in cubes)
            {
                cube.SetActive(false);
            }
            return;
        }
        else
        {
            foreach (GameObject cube in cubes)
            {
                cube.SetActive(true);
            }
            // Update spectrum data
            audioSource.GetSpectrumData(spectrumData, 0, FFTWindow.BlackmanHarris);

            // Calculate the frequency range indices
            int minIndex = Mathf.FloorToInt(frequencyRangeMin * spectrumData.Length / AudioSettings.outputSampleRate);
            int maxIndex = Mathf.FloorToInt(frequencyRangeMax * spectrumData.Length / AudioSettings.outputSampleRate);

            // Update cube scales and colors based on high-frequency spectrum data
            for (int i = 0; i < numCubes; i++)
            {
                int index = Mathf.FloorToInt((float)i / numCubes * (maxIndex - minIndex) + minIndex);
                float scale = Mathf.Lerp(cubes[i].transform.localScale.y, Mathf.Clamp(spectrumData[index] * maxScale, 0f, maxScale), updateSpeed);
                cubes[i].transform.localScale = new Vector3(scale, scale, scale);

                // Calculate color interpolation based on cube position
                float t = (float)i / numCubes;
                Color color = Color.Lerp(startColor, endColor, t);
                cubes[i].GetComponent<Renderer>().material.color = color;
            }
        }
    }
}

