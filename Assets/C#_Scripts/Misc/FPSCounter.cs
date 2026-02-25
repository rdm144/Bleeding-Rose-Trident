using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof (Text))]
public class FPSCounter : MonoBehaviour
{
    public Text myText;

    public int count;
    public int maxSamples = 100;
    public float totalTime;

    public void Start()
    {
        count = 0;
        totalTime = 0f;

        myText = GetComponent<Text>();

        Application.targetFrameRate = 60;
        //QualitySettings.vSyncCount = 1;
    }

    public void LateUpdate()
    {
        count++;
        totalTime += Time.unscaledDeltaTime;

        if (count >= maxSamples)
        {
            float fps = maxSamples / totalTime;
            DisplayFPS(fps);
            totalTime = 0f;
            count = 0;
        }
    }

    void DisplayFPS(float fps)
    {
        myText.text = fps.ToString() + " FPS";
    }
}
