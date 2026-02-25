using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class OptionsMenu : OverworldPauseMenu
{
#pragma warning disable 0649
    [SerializeField] PauseMenu pauseMenu;
    //[SerializeField] VideoMenu videoMenu;
    //[SerializeField] AudioMenu audioMenu;
    [SerializeField] ControlsMenu controlsMenu;
#pragma warning restore 0649

    private void Start()
    {
        SlideOut();
    }

    #region Button Functions
    public void Return()
    {
        pauseMenu.SlideIn();
        SlideOut();
    }

    
    #endregion
}
