using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public struct DialogBox
{
    //private SpriteRenderer _Backdrop;
    //private Text _NameTag;
    //private Text _Dialog;
    //private SpriteRenderer _Sprite;
    //private SpriteMask _Mask;
    //private SpriteRenderer _SpriteMaskBG;
    public Transform transform;

    // Accessor functions
    public SpriteRenderer BackDrop { get; private set; }
    public Text NameTag { get; private set; }
    public Text Dialog { get; private set; }
    public SpriteRenderer LeftSprite { get; set; }
    public SpriteRenderer RightSprite { get; set; }
    public SpriteMask Mask { get; private set; }
    public SpriteRenderer SpriteMaskBG { get; private set; }

    public DialogBox(Transform cutsceneCanvas) // Constructor. Requires transform of the cutsceneCanvas, cuz structs can't use transform.Find();
    {
        transform = cutsceneCanvas.Find("Dialog Box");
        BackDrop = transform.Find("Backdrop").GetComponent<SpriteRenderer>();
        NameTag = transform.Find("Name Tag").GetComponent<Text>();
        Dialog = transform.Find("Dialog").GetComponent<Text>();
        LeftSprite = transform.Find("Left Sprite").GetComponent<SpriteRenderer>();
        LeftSprite.color = new Color(1, 1, 1, 0);
        RightSprite = transform.Find("Right Sprite").GetComponent<SpriteRenderer>();
        RightSprite.color = new Color(1, 1, 1, 0);
        Mask = transform.Find("Sprite Mask").GetComponent<SpriteMask>();
        SpriteMaskBG = Mask.transform.Find("Sprite BG").GetComponent<SpriteRenderer>();
    }

    /// Finds all required components.
    /// Seperate function because constructors can't call functions.
    public void FindComponents(Transform cutsceneCanvas)
    {
        BackDrop = cutsceneCanvas.Find("Backdrop").GetComponent<SpriteRenderer>();
        NameTag = cutsceneCanvas.Find("Name Tag").GetComponent<Text>();
        Dialog = cutsceneCanvas.Find("Dialog").GetComponent<Text>();
        LeftSprite = cutsceneCanvas.Find("Left Sprite").GetComponent<SpriteRenderer>();
        RightSprite = cutsceneCanvas.Find("Right Sprite").GetComponent<SpriteRenderer>();
        Mask = cutsceneCanvas.Find("Sprite Mask").GetComponent<SpriteMask>();
        SpriteMaskBG = Mask.transform.Find("Sprite BG").GetComponent<SpriteRenderer>();
    }
}

public class CutsceneManager : MonoBehaviour
{
    [SerializeField] public SpriteRenderer ScreenFade;
    public DialogBox dialogBox;
    public ShopUI shopUI;
    const float LERP_SPEED = 15;
    const float DIALOG_BOX_ACTIVATED_Y = -350; //-440;
    const float DIALOG_BOX_DEACTIVATED_Y = -800; //-780;
    bool skipText;
    bool rollingText;

    // Start is called before the first frame update
    void Start()
    {
        dialogBox = new DialogBox(transform);
        skipText = false;
        rollingText = false;
        ScreenFade.color = new Color(ScreenFade.color.r, ScreenFade.color.g, ScreenFade.color.b, 1);
        StartCoroutine(FadeTransparent(ScreenFade, 0.5f));
    }

    // Update is called once per frame
    void Update()
    {
        if(rollingText) // only poll for input when rolling out text in dialog box
            PollInput();
    }

    public void PollInput()
    {
        if (Input.GetMouseButtonDown(0))
                skipText = true;
        if (Input.touches.Length > 0)
            foreach (Touch t in Input.touches)
                if (t.phase == TouchPhase.Began)
                {
                    skipText = true;
                    break;
                }     
    }

    public void SetScreenFadeColor(Color newColor)
    {
        ScreenFade.color = newColor;
    }

    // Fades a sprite down to alpha = 0 over a given number of seconds.
    public IEnumerator FadeTransparent(SpriteRenderer Sprite, float Seconds)
    {
        Color EndColor = new Color(Sprite.color.r, Sprite.color.g, Sprite.color.b, 0);
        float FrameRate = 60; // Change later?
        float AlphaDifference = Sprite.color.a - EndColor.a;
        float DeltaAlpha = AlphaDifference / (FrameRate * Seconds); // Often 1 / 60 * 1 second

        while (Sprite.color.a > 0)
        {
            Sprite.color = new Color(Sprite.color.r, Sprite.color.g, Sprite.color.b, Sprite.color.a - DeltaAlpha);
            yield return new WaitForFixedUpdate();
        }
        Sprite.color = EndColor;
    }

    // Fades a sprite down to a custom alpha over a given number of seconds. Custom alpha is clamped between 0 and 1.
    public IEnumerator FadeTransparent(SpriteRenderer Sprite, float Seconds, float EndAlpha)
    {
        EndAlpha = Mathf.Clamp01(EndAlpha);
        Color EndColor = new Color(Sprite.color.r, Sprite.color.g, Sprite.color.b, EndAlpha);
        float FrameRate = 60; // Change later?
        float AlphaDifference = Sprite.color.a - EndColor.a;
        float DeltaAlpha = AlphaDifference / (FrameRate * Seconds); // Often 1 / 60 * 1 second

        while (Sprite.color.a > EndAlpha)
        {
            Sprite.color = new Color(Sprite.color.r, Sprite.color.g, Sprite.color.b, Sprite.color.a - DeltaAlpha);
            yield return new WaitForFixedUpdate();
        }
        Sprite.color = EndColor;
    }

    // Fades a sprite up to alpha = 1 over a given number of seconds.
    public IEnumerator FadeOpaque(SpriteRenderer Sprite, float Seconds)
    {
        Color EndColor = new Color(Sprite.color.r, Sprite.color.g, Sprite.color.b, 1);
        float FrameRate = 60; // Change later?
        float AlphaDifference = EndColor.a - Sprite.color.a;
        float DeltaAlpha = AlphaDifference / (FrameRate * Seconds); // Often 1 / 60 * 1 second

        while (Sprite.color.a < 1)
        {
            Sprite.color = new Color(Sprite.color.r, Sprite.color.g, Sprite.color.b, Sprite.color.a + DeltaAlpha);
            yield return new WaitForFixedUpdate();
        }
        Sprite.color = EndColor;
    }

    // Fades a sprite up to a custom alpha over a given number of seconds. Custom alpha is clamped between 0 and 1.
    public IEnumerator FadeOpaque(SpriteRenderer Sprite, float Seconds, float EndAlpha)
    {
        EndAlpha = Mathf.Clamp01(EndAlpha);
        Color EndColor = new Color(Sprite.color.r, Sprite.color.g, Sprite.color.b, EndAlpha);
        float FrameRate = 60; // Change later?
        float AlphaDifference = EndColor.a - Sprite.color.a;
        float DeltaAlpha = AlphaDifference / (FrameRate * Seconds); // Often 1 / 60 * 1 second

        while (Sprite.color.a < EndAlpha)
        {
            Sprite.color = new Color(Sprite.color.r, Sprite.color.g, Sprite.color.b, Sprite.color.a + DeltaAlpha);
            yield return new WaitForFixedUpdate();
        }
        Sprite.color = EndColor;
    }

    // Slides the dialog box down from the top of the screen.
    public IEnumerator SlideInDialogBox()
    {
        dialogBox.Dialog.text = ""; // Reset text
        Vector2 Target = new Vector2(dialogBox.transform.localPosition.x, DIALOG_BOX_ACTIVATED_Y);
        while(dialogBox.transform.localPosition.y < DIALOG_BOX_ACTIVATED_Y - 0.5f)
        {
            dialogBox.transform.localPosition = Vector2.Lerp(dialogBox.transform.localPosition, Target, LERP_SPEED * Time.fixedDeltaTime);
            yield return new WaitForFixedUpdate();
        }
        dialogBox.transform.localPosition = Target;
    }

    // Slides the dialog box up beyond the top of the screen.
    public IEnumerator SlideOutDialogBox()
    {
        Vector2 Target = new Vector2(dialogBox.transform.localPosition.x, DIALOG_BOX_DEACTIVATED_Y);
        while (dialogBox.transform.localPosition.y > DIALOG_BOX_DEACTIVATED_Y + 0.5f)
        {
            dialogBox.transform.localPosition = Vector2.Lerp(dialogBox.transform.localPosition, Target, LERP_SPEED * Time.fixedDeltaTime);
            yield return new WaitForFixedUpdate();
        }
        dialogBox.transform.localPosition = Target;
        dialogBox.Dialog.text = ""; // Reset text
    }

    // Creates rolling text.
    public IEnumerator RollText(string FullText)
    {
        string currentText = "";
        char currentChar = 'a';
        int startIndex = 0;
        int textLength = FullText.Length;
        //bool playSound = true;
        const float TEXT_RATE = 0.02f;

        skipText = false; // Reset skip state
        rollingText = true; // Begin polling for input in Update()
        while (startIndex < textLength)
        {
            currentChar = FullText[startIndex]; // find the next character
            currentText += currentChar; // add that character to the current text
            if (skipText == false)
            {
                /*if (playSound == true) // Play a sound on every other character
                {
                    am.playSFX("boop");
                    playSound = false;
                }
                else
                    playSound = true; */
                dialogBox.Dialog.text = currentText; // display current text to dialog box
                yield return new WaitForSeconds(TEXT_RATE); // wait a fraction of a second
                startIndex++; // advance index to next character
            }
            else // Player is skipping the rolling portion
            {
                dialogBox.Dialog.text = FullText; // Display full text
                skipText = false; // get ready to read next input
                break; // break from loop
            }
        }
        yield return new WaitForFixedUpdate(); // Wait a frame, just in case.
        yield return new WaitWhile(() => (skipText == false)); // wait for player to advance text to new line
        rollingText = false; // Stop polling input in Update()
    }
}