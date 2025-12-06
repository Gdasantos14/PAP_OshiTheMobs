using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletDeleater : MonoBehaviour
{
    //lifetime = range / bulletspeed
    private float lifeTime;
    private bool bounce = false;
    public bool isEnemyBullet = false;
    private Vector2 playerPos;

    void Start()
    {
        lifeTime = StatsController.GetLifetime;
        if (!isEnemyBullet)
        {
            transform.localScale = new Vector2(StatsController.GetBulletSize, StatsController.GetBulletSize);
            Invoke("FallDelay", lifeTime);
        }
    }
    public void Update()
    {
        if (isEnemyBullet)
        {
            transform.position = Vector2.MoveTowards(transform.position, playerPos, 5f * Time.deltaTime);
            Invoke("FallDelay", lifeTime);
        }
    }

    public void FallDelay()
    {
        Destroy(gameObject);
    }


    private void OnCollisionEnter(Collision col)
    {
        if (col.gameObject.tag == "Object" || col.gameObject.tag == "Wall")
        {
            Destroy(gameObject);
        }

        if (col.gameObject.tag == "Hitbox" && !isEnemyBullet)
        {
            col.gameObject.GetComponent<BossController>().Damage();
            Destroy(gameObject);
        }
        if (col.gameObject.tag == "Tako" && !isEnemyBullet)
        {
            col.gameObject.GetComponent<TakoController>().Damage();
            Destroy(gameObject);
        }
        if (col.gameObject.tag == "EnemyBullet")
        {
            Destroy(gameObject);
        }
        if ((col.gameObject.tag == "Enemy" && !isEnemyBullet))
        {
            col.gameObject.GetComponent<EnemyController>().Damage();
            if (!bounce)
            {
                Destroy(gameObject);
            }
        }
        if (col.gameObject.tag == "Player" && isEnemyBullet)
        {
            StatsController.DamagePlayer(1);
            Destroy(gameObject);
        }
    }
    public void GetPlayer(Transform player)
    {
        playerPos = player.position;
    }
}
