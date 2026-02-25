using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Stickman_Animator : MonoBehaviour
{
    Animator anim;
    PlayerMovement pm;

    // Start is called before the first frame update
    void Start()
    {
        anim = GetComponent<Animator>();
        pm = GetComponent<PlayerMovement>();
    }

    private void Update()
    {
        //VerticalMovement();
        //HorizontalMovement();
    }
    /*
    public void VerticalMovement()
    {
        //Upward movement. Check if UP is pressed without DOWN
        if (pm.UpInput)
        {
            //Enable upward running animation. Disable downward running animation
            anim.SetBool("Run_Up", true);
            anim.SetBool("Run_Down", false);
        }

        //Downward movement. Check if DOWN is pressed without UP
        else if (pm.DownInput)
        {
            //Enable downward running animation. Disable upward running animation
            anim.SetBool("Run_Down", true);
            anim.SetBool("Run_Up", false);
        }

        //Do nothing if no input, or both if both inputs are detected
        else
        {
            //Disable both upward and downward running animations
            anim.SetBool("Run_Up", false);
            anim.SetBool("Run_Down", false);
        }
    }

    public void HorizontalMovement()
    {
        //Leftward movement. Check if LEFT is pressed without RIGHT
        if (pm.LeftInput)
        {
            //Enable leftward running animation. Disable rightward running animation
            anim.SetBool("Run_Left", true);
            anim.SetBool("Run_Right", false);
        }
        else if (pm.RightInput)
        {
            //Enable rightward running animation. Disable leftward running animation
            anim.SetBool("Run_Right", true);
            anim.SetBool("Run_Left", false);
        }
        else //Do nothing if no input, or both if both inputs are detected
        {
            //Disable both leftward and rightward running animation
            anim.SetBool("Run_Left", false);
            anim.SetBool("Run_Right", false);
        }
    }
    */
}
