using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DamageText : MonoBehaviour
{
    Text myText;
    private const float speed = 10f;
    private float frameCounter;
    public float MaxFrames { private get; set; }
    private float targetY;
    Vector3 targetPos;
    Camera Cam;

    // Start is called before the first frame update
    void Start()
    {
        frameCounter = 0;
        MaxFrames = 30;
        targetY = 0.5f;
        targetPos = transform.position + (Vector3.up * targetY);
        Cam = Camera.main;
        GetComponent<Canvas>().worldCamera = Cam;
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = Vector3.Lerp(transform.position, targetPos, speed * Time.deltaTime);
        //transform.LookAt(Cam.transform.position);
    }

    private void FixedUpdate()
    {
        if (frameCounter < MaxFrames)
            frameCounter++;
        else
            Destroy(gameObject);
    }

    public void SetText(string s)
    {
        myText = GetComponentInChildren<Text>();
        myText.text = s;
        myText.color = Color.black;
    }

    public void SetText(string s, Color c)
    {
        myText = GetComponentInChildren<Text>();
        myText.text = s;
        myText.color = c;
    }

    public void SetTargetY(float offset)
    {
        targetY = offset;
        targetPos = transform.position + (Vector3.up * targetY);
    }
}
