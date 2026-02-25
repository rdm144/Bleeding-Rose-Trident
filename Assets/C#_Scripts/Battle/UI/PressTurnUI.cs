using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PressTurnUI : MonoBehaviour
{
#pragma warning disable 0649
    [SerializeField] GameObject pressTurn;
    [SerializeField] Transform content;
    [SerializeField] Text tagText;
    [SerializeField] GameObject playerBanner;
    [SerializeField] GameObject enemyBanner;
#pragma warning restore 0649

    const float OFFSCREEN_BANNER_X = 911;
    List<GameObject> pressTurnQueue = new List<GameObject>();

    // Start is called before the first frame update
    void Start()
    {
    }

    public void RemoveTurns(int numTurns)
    {
        for(int i = 0; i < numTurns; i++)
        {
            if (pressTurnQueue[0] != null)
            {
                Destroy(pressTurnQueue[0]);
                pressTurnQueue.RemoveAt(0);
            }
        }     
    }

    public void AddTurns(int numTurns)
    {
        for(int i = 0; i < numTurns; i++)
        {
            GameObject turn = Instantiate(pressTurn, content);
            pressTurnQueue.Add(turn);
        }
    }

    public void SetTurnTag(string tag)
    {
        tagText.text = tag;
    }

    public void DisplayBanner(bool player)
    {
        if (player)
            StartCoroutine(BannerTransition(playerBanner));
        else
            StartCoroutine(BannerTransition(enemyBanner));
    }

    public int GetCurrentPressTurnCount()
    {
        return pressTurnQueue.Count;
    }

    IEnumerator BannerTransition(GameObject banner)
    {
        Transform BG = banner.transform.Find("BG");
        Transform Mid = banner.transform.Find("Mid");
        Text text = Mid.transform.Find("Text").GetComponent<Text>();
        float initX = 1600;
        float midX = -1 * initX;
        float lerpSpeed = 20;

        banner.transform.localPosition = new Vector2(OFFSCREEN_BANNER_X, banner.transform.localPosition.y); // Set initial position

        while (BG.transform.localPosition.x > midX + 1) // Lerp in BG
        {
            Vector2 target = new Vector2(midX, BG.localPosition.y);
            BG.transform.localPosition = Vector2.Lerp(BG.transform.localPosition, target, lerpSpeed * Time.fixedDeltaTime);
            yield return new WaitForFixedUpdate();
        }

        while (Mid.transform.localPosition.x > midX + 1) // Lerp in Mid
        {
            Vector2 target = new Vector2(midX, Mid.localPosition.y);
            Mid.transform.localPosition = Vector2.Lerp(Mid.transform.localPosition, target, lerpSpeed * Time.fixedDeltaTime);
            yield return new WaitForFixedUpdate();
        }

        // Lerp light across

        yield return new WaitForSeconds(0.25f); // wait

        Image BGSprite = BG.GetComponent<Image>(); // Fade out BG, Mid, and Text
        Image MidSprite = Mid.GetComponent<Image>();
        Color BGtarget = new Color(BGSprite.color.r, BGSprite.color.g, BGSprite.color.b, 0);
        Color Midtarget = new Color(MidSprite.color.r, MidSprite.color.g, MidSprite.color.b, 0);
        Color TextTarget = new Color(text.color.r, text.color.g, text.color.b, 0);
        while (BGSprite.color.a > 0.05f)
        {
            BGSprite.color = Color.Lerp(BGSprite.color, BGtarget, lerpSpeed * Time.fixedDeltaTime);
            MidSprite.color = Color.Lerp(MidSprite.color, Midtarget, lerpSpeed * Time.fixedDeltaTime);
            text.color = Color.Lerp(text.color, TextTarget, lerpSpeed * Time.fixedDeltaTime);
            yield return new WaitForFixedUpdate();
        }

        // reset banner
        BG.transform.localPosition = new Vector2(0, BG.transform.localPosition.y);
        Mid.transform.localPosition = new Vector2(0, Mid.transform.localPosition.y);
        BGSprite.color = new Color(BGSprite.color.r, BGSprite.color.g, BGSprite.color.b, 1);
        MidSprite.color = new Color(MidSprite.color.r, MidSprite.color.g, MidSprite.color.b, 1);
        text.color = new Color(text.color.r, text.color.g, text.color.b, 1);
    }
}
