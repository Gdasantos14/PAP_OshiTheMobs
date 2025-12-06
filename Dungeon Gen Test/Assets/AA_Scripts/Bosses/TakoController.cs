using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[System.Serializable]
public class Tako
{
    public int id;
    public string name;
    public float enemyHP;
}

public class TakoController : MonoBehaviour
{
    GameObject player;
    public Boss tako;
    public void Damage()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        DoorMoveCamera doorMoveCamera = player.GetComponent<DoorMoveCamera>();
        tako.enemyHP -= StatsController.GetDamage;
        if (tako.enemyHP <= 0)
        {
            doorMoveCamera.DetectEnemyInCurrentRoom();
            Destroy(gameObject);
        }
    }
}
