using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MariaAnimator : MonoBehaviour
{
    Animator anim;
    public PlayerMovement pm;
    SpriteRenderer sr;
    const float DASH_ANIM_SPEED = 1.5f;

    // Start is called before the first frame update
    void Start()
    {
        anim = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        if(pm.IsDead == false)
        {
            SetLayerWeights();
            VerticalMovement();
            HorizontalMovement();
        }
    }

    void VerticalMovement()
    {
        float y = pm.yAxis;
        if (Mathf.Abs(y) <= 0.25f)
            y = 0;
        else if (Mathf.Sign(y) > 0)
            y = 1;
        else
            y = -1;
        anim.SetInteger("VerticalAxis", (int)y);
    }

    void HorizontalMovement()
    {
        float x = pm.xAxis;
        if (Mathf.Abs(x) <= 0.25f)
            x = 0;
        else if (Mathf.Sign(x) > 0)
            x = 1;
        else
            x = -1;
        anim.SetInteger("HorizontalAxis", (int)x);
        if (x == 1) sr.flipX = false;
        else if (x == -1) sr.flipX = true;
    }

    void SetLayerWeights()
    {
        // Check if moving
        if((pm.yAxis != 0 || pm.xAxis != 0) && anim.GetLayerWeight(1) != 1)
        {
            anim.SetLayerWeight(0, 0);
            anim.SetLayerWeight(1, 1);
            AnimatorClipInfo[] info = anim.GetCurrentAnimatorClipInfo(1);
            anim.Play(info[0].clip.name, 1, 0f);
        }
        else if(pm.yAxis == 0 && pm.xAxis == 0 && anim.GetLayerWeight(1) == 1)
        {
            anim.SetLayerWeight(0, 1);
            anim.SetLayerWeight(1, 0);
        }
    }
}