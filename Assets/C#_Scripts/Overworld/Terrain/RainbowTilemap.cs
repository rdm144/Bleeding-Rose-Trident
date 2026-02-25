using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class RainbowTilemap : MonoBehaviour
{
    public float CycleTimeSeconds = 10;

    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine(Rainbow());
    }

    IEnumerator Rainbow()
    {
        // Creates rainbow effect on sprite
        Tilemap sr = GetComponent<Tilemap>();
        char currentColor = 'b';
        float step = Time.fixedDeltaTime / CycleTimeSeconds; //0.1f;

        //sr.color = new Color(1, 0, 0, 1); // Start on full red
        bool up = true;
        while (true)
        {
            switch (currentColor)
            {
                case 'r':
                    if (up) // increase to 1
                    {
                        if (sr.color.r < 1)
                            sr.color = new Color(sr.color.r + step, sr.color.g, sr.color.b, sr.color.a);
                        else
                        {
                            up = !up; // go down next
                            currentColor = 'g';
                        }
                    }
                    else // decrease to 0
                    {
                        if (sr.color.r > 0)
                            sr.color = new Color(sr.color.r - step, sr.color.g, sr.color.b, sr.color.a);
                        else
                        {
                            up = !up; // go up next
                            currentColor = 'g';
                        }
                    }
                    break;
                case 'g':
                    if (up) // increase to 1
                    {
                        if (sr.color.g < 1)
                            sr.color = new Color(sr.color.r, sr.color.g + step, sr.color.b, sr.color.a);
                        else
                        {
                            up = !up; // go down next
                            currentColor = 'b';
                        }
                    }
                    else // decrease to 0
                    {
                        if (sr.color.g > 0)
                            sr.color = new Color(sr.color.r, sr.color.g - step, sr.color.b, sr.color.a);
                        else
                        {
                            up = !up; // go up next
                            currentColor = 'b';
                        }
                    }
                    break;
                case 'b':
                    if (up) // increase to 1
                    {
                        if (sr.color.b < 1)
                            sr.color = new Color(sr.color.r, sr.color.g, sr.color.b + step, sr.color.a);
                        else
                        {
                            up = !up; // go down next
                            currentColor = 'r';
                        }
                    }
                    else // decrease to 0
                    {
                        if (sr.color.b > 0)
                            sr.color = new Color(sr.color.r, sr.color.g, sr.color.b - step, sr.color.a);
                        else
                        {
                            up = !up; // go up next
                            currentColor = 'r';
                        }
                    }
                    break;
            }
            yield return new WaitForFixedUpdate();
        }
    }
}
