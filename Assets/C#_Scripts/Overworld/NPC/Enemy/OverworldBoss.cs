using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class OverworldBoss : OverworldEnemy
{
    public Vector2 RespawnLoc;

    // Start is called before the first frame update
    void Start()
    {
        Player = GameObject.FindGameObjectWithTag("Player");
    }

    // Update is called once per frame
    void Update() {}

    // Update is called once per frame
    void FixedUpdate() { }

    protected override void OnTriggerEnter2D(Collider2D collision) {}

    public void StartTransition()
    {
        StartCoroutine(TransitionToBattle());
    }

    // Controls the visual effects for transitioning to a battle
    protected override IEnumerator TransitionToBattle()
    {
        DontDestroyOnLoad(transform.parent); // keep enemy when loading into battle mode

        cs.SetScreenFadeColor(new Color(1, 1, 1, 0)); // set screenfade to transparent white
        AsyncOperation op = SceneManager.LoadSceneAsync("Battle", LoadSceneMode.Single); // begin async loading battle

        SaveDataManager.Load(SaveType.Player); // Save respawn point
        if(RespawnLoc != null && RespawnLoc != Vector2.zero)
        {
            SaveDataManager.playerdata.progress.respawnPointX = RespawnLoc.x;
            SaveDataManager.playerdata.progress.respawnPointY = RespawnLoc.y;
        }
        else
        {
            SaveDataManager.playerdata.progress.respawnPointX = Player.transform.position.x;
            SaveDataManager.playerdata.progress.respawnPointY = Player.transform.position.y;
        }
        SaveDataManager.Save(SaveType.Player);
        //Debug.Log("Respawn Position saved as: " + Player.transform.position.x + ", " + Player.transform.position.y);

        op.allowSceneActivation = false; // prevent immediate scene switch
        yield return cs.FadeOpaque(cs.ScreenFade, 0.5f); // fade to white

        yield return new WaitUntil(() => op.progress == 0.9f); // wait for battle to load
        op.allowSceneActivation = true;
    }
}
