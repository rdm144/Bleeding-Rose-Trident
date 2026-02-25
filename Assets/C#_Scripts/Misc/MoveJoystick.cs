using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoveJoystick : MonoBehaviour
{
    private FixedJoystick myJoystick;
    const float OffScreenY = -820;
    const float OnScreenY = -420;
    public float lerpspeed = 10;

    private void Start()
    {
        if (myJoystick == null)
            myJoystick = GetComponent<FixedJoystick>();
    }

    public void SlideIn()
    {
        StopAllCoroutines();
        StartCoroutine(SlideUp());
    }

    public IEnumerator SlideUp()
    {
        RectTransform rekt = GetComponent<RectTransform>();
        Vector3 target = new Vector3(rekt.localPosition.x, OnScreenY, rekt.localPosition.z);
        while (rekt.localPosition.y < target.y - 0.5f)
        {
            rekt.localPosition = Vector3.Lerp(rekt.localPosition, target, lerpspeed * Time.fixedDeltaTime);
            yield return new WaitForFixedUpdate();
        }
        rekt.localPosition = target;
        if (myJoystick == null)
            myJoystick = GetComponent<FixedJoystick>();
        myJoystick.ResetInput();
        myJoystick.enabled = true;
        
    }

    public void SlideOut()
    {
        StopAllCoroutines();
        if(myJoystick == null)
            myJoystick = GetComponent<FixedJoystick>();
        myJoystick.ResetInput();
        myJoystick.enabled = false;
        StartCoroutine(SlideDown());
    }

    public IEnumerator SlideDown()
    {
        RectTransform rekt = GetComponent<RectTransform>();
        Vector3 target = new Vector3(rekt.localPosition.x, OffScreenY, rekt.localPosition.z);
        while (rekt.localPosition.y > target.y + 0.5f)
        {
            rekt.localPosition = Vector3.Lerp(rekt.localPosition, target, 0.5f * lerpspeed * Time.fixedDeltaTime);
            yield return new WaitForFixedUpdate();
        }
        rekt.localPosition = target;
    }
}
