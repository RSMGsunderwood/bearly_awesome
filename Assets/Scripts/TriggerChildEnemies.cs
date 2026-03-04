using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TriggerChildEnemies : MonoBehaviour
{
    public List<HiddenEnemy> enemies;

    public void TriggerEnemies()
    {
        for (int i = 0; i < enemies.Count; i++)
            enemies[i].RevealEnemy();
    }
}
