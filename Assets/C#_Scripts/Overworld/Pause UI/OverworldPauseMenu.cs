using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OverworldPauseMenu : MonoBehaviour
{
    protected const float ACTIVATED_X = 0;
    protected const float DEACTIVATED_X = 717;
    protected const float LERP_SPEED = 10;

    #region Sliding Functions
    public virtual void SlideIn()
    {
        StopAllCoroutines();
        StartCoroutine(SlideLeft());
    }

    protected virtual IEnumerator SlideLeft()
    {
        RectTransform rekt = GetComponent<RectTransform>();
        Vector3 target = new Vector3(ACTIVATED_X, rekt.localPosition.y, rekt.localPosition.z);
        while (rekt.localPosition.x > target.x + 0.5f)
        {
            rekt.localPosition = Vector3.Lerp(rekt.localPosition, target, LERP_SPEED * Time.fixedUnscaledDeltaTime);
            yield return new WaitForEndOfFrame();
        }
        rekt.localPosition = target;
    }

    public virtual void SlideOut()
    {
        StopAllCoroutines();
        StartCoroutine(SlideRight());
    }

    protected virtual IEnumerator SlideRight()
    {
        RectTransform rekt = GetComponent<RectTransform>();
        Vector3 target = new Vector3(DEACTIVATED_X, rekt.localPosition.y, rekt.localPosition.z);
        while (rekt.localPosition.x < target.x - 0.5f)
        {
            rekt.localPosition = Vector3.Lerp(rekt.localPosition, target, LERP_SPEED * Time.fixedUnscaledDeltaTime);
            yield return new WaitForEndOfFrame();
        }
        rekt.localPosition = target;
    }
    #endregion
}
