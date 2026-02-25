using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyTracker : MonoBehaviour
{
    /*
     * Player enters a battle with an OverworldEnemy.
     * OverworldEnemy tells EnemyTracker to store its child index in save data.
     * If OverworldEnemy loses, the battle will add the saved child index to the graveyard list.
     * Upon returning to overworld, EnemyTracker will remove all OverworldEnemies stored in the graveyard list.
     */

    public List<OverworldEnemy> Enemies;
    public List<OverworldEnemy> DeadEnemies;

    // Start is called before the first frame update
    void Start()
    {
        Enemies = new List<OverworldEnemy>();
        DeadEnemies = new List<OverworldEnemy>();
        FindAllEnemiesOnMap();
        RemoveDeadEnemies();
    }

    void FindAllEnemiesOnMap()
    {
        for (int i = 0; i < transform.childCount; i++)
        {
            if (transform.GetChild(i).GetComponentInChildren<OverworldEnemy>() != null)
                Enemies.Add(transform.GetChild(i).GetComponentInChildren<OverworldEnemy>());
        }
    }

    void RemoveDeadEnemies()
    {
        SaveDataManager.Load(SaveType.Player);
        foreach (int i in SaveDataManager.playerdata.progress.Graveyard)
        {
            //Debug.Log("index " + i + " is in the graveyard");
            DeadEnemies.Add(Enemies[i]);
            Enemies[i].Deactivate();
        }
    }

    public void PreparingToBattle(OverworldEnemy oe)
    {
        if(Enemies.Contains(oe))
        {
            int index = Enemies.IndexOf(oe);
            SaveDataManager.Load(SaveType.Player);
            SaveDataManager.playerdata.progress.CurrentEncounterID = index;
            SaveDataManager.Save(SaveType.Player);
            //Debug.Log("Current encounter ID saved as " + index);
        }
    }
}
