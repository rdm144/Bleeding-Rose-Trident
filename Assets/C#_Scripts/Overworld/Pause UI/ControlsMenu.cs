using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ControlsMenu : OverworldPauseMenu
{
#pragma warning disable 0649
    [SerializeField] PauseMenu pauseMenu;
    [SerializeField] Toggle stick;
    [SerializeField] Toggle tap;
#pragma warning restore 0649

    // Start is called before the first frame update
    void Start()
    {
        InitializeToggle();
        SlideOut();
    }

    void InitializeToggle()
    {
        SaveDataManager.Load(SaveType.Config);
        if (SaveDataManager.configdata.controlSettings.controlType == ControlSettings.ControlType.Joystick)
            stick.isOn = true;
        else
            tap.isOn = true;
    }

    #region Button Functions
    public void SaveToggleSetting()
    {
        ControlSettings.ControlType type;
        if (stick.isOn)
            type = ControlSettings.ControlType.Joystick;
        else
            type = ControlSettings.ControlType.Tap;

        SaveDataManager.Load(SaveType.Config);
        SaveDataManager.configdata.controlSettings.controlType = type;
        SaveDataManager.Save(SaveType.Config);
    }

    public void Return()
    {
        pauseMenu.SlideIn();
        SlideOut();
    }
    #endregion
}
