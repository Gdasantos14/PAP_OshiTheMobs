using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class Boss
{
    public int id;
    public string name;
    public float enemyHP;
}

public class BossController : MonoBehaviour
{
    GameObject player;
    public Boss boss;
    GameObject elevator;
    private void Start()
    {
        elevator = GameObject.FindGameObjectWithTag("trapDoor");
        if (elevator != null)
        {
            elevator.SetActive(false);
        }
    }

    public void Damage()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        DoorMoveCamera doorMoveCamera = player.GetComponent<DoorMoveCamera>();
        boss.enemyHP -= StatsController.GetDamage;
        if (boss.enemyHP <= 0)
        {
            elevator.SetActive(true);
            doorMoveCamera.DetectBossInCurrentRoom();
            Destroy(gameObject);
        }
    }

}
