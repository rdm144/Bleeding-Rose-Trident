using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : OverworldPauseMenu
{
#pragma warning disable 0649
    //[SerializeField] VideoMenu videoMenu;
    //[SerializeField] AudioMenu audioMenu;
    [SerializeField] ControlsMenu controlsMenu;
#pragma warning restore 0649

    PlayerMovement player;

    // Start is called before the first frame update
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerMovement>();
    }

    #region Button Functions
    public void Pause()
    {
        Time.timeScale = 0;
        SlideIn();
    }

    public void Resume()
    {
        SlideOut();
        Time.timeScale = 1;
        player.UpdateControlType();
    }

    /*
    public void Video()
    {
        videoMenu.SlideIn();
        SlideOut();
    }

    public void Audio()
    {
        audioMenu.SlideIn();
        SlideOut();
    }
    */
    public void Controls()
    {
        controlsMenu.SlideIn();
        SlideOut();
    }

    public void ResetSaveFiles()
    {
        SaveDataManager.RebuildFile(SaveType.Config);
        SaveDataManager.RebuildFile(SaveType.Player);
        Time.timeScale = 1;
        SceneManager.LoadScene("Title");
    }

    public void ReturnToTitle()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene("Title");
    }

    public void QuitGame()
    {
        Time.timeScale = 1;
        Application.Quit();
    }
    #endregion
}