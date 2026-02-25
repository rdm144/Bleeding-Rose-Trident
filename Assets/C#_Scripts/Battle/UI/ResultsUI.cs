using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ResultsUI : MonoBehaviour
{
    protected const float ACTIVATED_X = 0;
    protected const float DEACTIVATED_X = -1350;
    protected const float LERP_SPEED = 10;
    bool transitioning;

    private void Start()
    {
        transitioning = false;
        SlideOut();
    }

    public void ExitBattle()
    {
        if(!transitioning)
        {
            transitioning = true;
            StartCoroutine(Transition());
        }
    }

    IEnumerator Transition()
    {
        Debug.Log("Transitioning back to dev map");
        CutsceneManager cm = GameObject.FindGameObjectWithTag("CutsceneCanvas").GetComponent<CutsceneManager>();
        cm.ScreenFade.color = new Color(0, 0, 0, 0);
        SaveDataManager.Load(SaveType.Player);
        SaveDataManager.playerdata.progress.SendToGraveyard();
        SaveDataManager.Save(SaveType.Player);
        yield return cm.FadeOpaque(cm.ScreenFade, 1);
        SceneManager.LoadScene("Dev_Map");
    }

    #region Sliding Functions
    public virtual void SlideIn()
    {
        StopAllCoroutines();
        StartCoroutine(SlideRight());
    }

    protected virtual IEnumerator SlideLeft()
    {
        RectTransform rekt = GetComponent<RectTransform>();
        Vector3 target = new Vector3(DEACTIVATED_X, rekt.localPosition.y, rekt.localPosition.z);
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
        StartCoroutine(SlideLeft());
    }

    protected virtual IEnumerator SlideRight()
    {
        RectTransform rekt = GetComponent<RectTransform>();
        Vector3 target = new Vector3(ACTIVATED_X, rekt.localPosition.y, rekt.localPosition.z);
        while (rekt.localPosition.x < target.x - 0.5f)
        {
            rekt.localPosition = Vector3.Lerp(rekt.localPosition, target, LERP_SPEED * Time.fixedUnscaledDeltaTime);
            yield return new WaitForEndOfFrame();
        }
        rekt.localPosition = target;
    }
    #endregion
}
