using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BottomUI : MonoBehaviour
{
    const float botY = -190;
    const float anchorY = 0;
    public bool IsOpen { get; protected set; }

    private void Start()
    {
        IsOpen = false;
    }

    public void SlideIn()
    {
        StopAllCoroutines();
        StartCoroutine(SlideUp());
    }

    IEnumerator SlideUp()
    {
        float lerpspeed = 10;
        RectTransform rekt = GetComponent<RectTransform>();
        Vector3 target = new Vector3(rekt.localPosition.x, anchorY, rekt.localPosition.z);
        while (rekt.localPosition.y < target.y - 0.5f)
        {
            rekt.localPosition = Vector3.Lerp(rekt.localPosition, target, lerpspeed * Time.fixedDeltaTime);
            yield return new WaitForFixedUpdate();
        }
        rekt.localPosition = target;
        IsOpen = true;
    }

    public void SlideOut()
    {
        StopAllCoroutines();
        StartCoroutine(SlideDown());
    }

    IEnumerator SlideDown()
    {
        float lerpspeed = 10;
        RectTransform rekt = GetComponent<RectTransform>();
        Vector3 target = new Vector3(rekt.localPosition.x, botY, rekt.localPosition.z);
        while (rekt.localPosition.y > target.y + 0.5f)
        {
            rekt.localPosition = Vector3.Lerp(rekt.localPosition, target, lerpspeed * Time.fixedDeltaTime);
            yield return new WaitForFixedUpdate();
        }
        rekt.localPosition = target;
        IsOpen = false;
    }
}