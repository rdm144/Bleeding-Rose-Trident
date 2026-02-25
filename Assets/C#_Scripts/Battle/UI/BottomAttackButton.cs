using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BottomAttackButton : MonoBehaviour
{
    TurnManager tm;

    // Start is called before the first frame update
    void Start()
    {
        tm = GameObject.FindGameObjectWithTag("TurnManager").GetComponent<TurnManager>();
    }

    // Update is called once per frame
    void Update()
    {
    }

    public void Open()
    {
        if(tm.PlayerTurn && tm.PlayerList.Count > 0) // check if player turn and there are players on the field
        {
            AttackUI aui;
            aui = tm.CurrentPlayerActor.aui; // find current actor from turnManager and get actors attack ui
            aui.Open();
        }
    }

    public void Close()
    {
        if (tm.PlayerTurn && tm.PlayerList.Count > 0) // check if player turn and there are players on the field
        {
            AttackUI aui;
            aui = tm.CurrentPlayerActor.aui; // find current actor from turnManager and get actors attack ui
            aui.Close();
        }
    }

    public void Toggle()
    {
        if (tm.PlayerTurn && tm.PlayerList.Count > 0) // check if player turn and there are players on the field
        {
            AttackUI aui;
            aui = tm.CurrentPlayerActor.aui; // find current actor from turnManager and get actors attack ui
            aui.Toggle();
        }
    }
}