using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public enum EnemyState
{
    Wander,
    Hunt,
    Die
};
public enum EnemyType
{
    Melee,
    Contact,
    Ranged,
    Both
};

[System.Serializable]
public class Enemy
{
    public int id;
    public string name;
    public int finalBlows;
    public int seen;
    public int defeated;
    public Sprite enemyImage;
    public float shotSpeed;
    public float attackRange;
    public float speed;
    public float enemyHP;
    public int damage;
}

public class EnemyController : MonoBehaviour
{
    GameObject player;
    public Enemy enemy;
    public EnemyType enemyType;
    public EnemyState currState = EnemyState.Wander;
    public GameObject bulletPrefab;
    private bool chooseDir = false;
    private bool dead = false;
    private Vector3 randomDir;
    private static float dmgInv = 10000f;
    public static bool canDamage = true;
    public bool canAttack = true;
    public float attackCooldown = 2f;
    private NavMeshAgent enemyAI;
    bool enemiesAlive;
    bool bossAlive;
    // Start is called before the first frame update
    void Start()
    {
        enemyAI = GetComponent<NavMeshAgent>();
        player = GameObject.FindGameObjectWithTag("Player");
        GameObject childObject = transform.GetChild(0).gameObject;
        enemy.enemyImage = childObject.GetComponent<SpriteRenderer>().sprite;
    }

    // Update is called once per frame
    void Update()
    {
        if (InRange(enemy.attackRange) && currState != EnemyState.Die)
        {
            if (currState != EnemyState.Hunt)
            {
                switch (enemyType)
                {
                    case EnemyType.Ranged:
                        canAttack = true;
                        break;
                    case EnemyType.Both:
                        canAttack = true;
                        break;
                }
            }
            currState = EnemyState.Hunt;
        }
        else if (!InRange(enemy.attackRange) && currState != EnemyState.Die)
        {
            currState = EnemyState.Wander;
        }
        switch (currState)
        {
            case EnemyState.Wander:
                Wander();
                break;
            case EnemyState.Hunt:
                Hunt();
                break;
            case EnemyState.Die:
                break;
        }
    }

    private bool InRange(float attackRange)
    {
        return Vector3.Distance(transform.position, player.transform.position) <= attackRange;
    }
    void Wander()
    {
        switch (enemyType)
        {
            case (EnemyType.Melee):
                if (!chooseDir)
                {
                    StartCoroutine(ChooseDir());
                }
                transform.position += -transform.right * enemy.speed * Time.deltaTime;
                if (InRange(enemy.attackRange))
                {
                    currState = EnemyState.Hunt;
                }
                break;
            case (EnemyType.Contact):
                if (!chooseDir)
                {
                    StartCoroutine(ChooseDir());
                }
                transform.position += -transform.right * enemy.speed * Time.deltaTime;
                if (InRange(enemy.attackRange))
                {
                    currState = EnemyState.Hunt;
                }
                break;
            case (EnemyType.Both):
                if (!chooseDir)
                {
                    StartCoroutine(ChooseDir());
                }
                transform.position += -transform.right * enemy.speed * Time.deltaTime;
                if (InRange(enemy.attackRange))
                {
                    canAttack = true;
                    currState = EnemyState.Hunt;
                }
                break;
            case (EnemyType.Ranged):
                canAttack = false;
                break;
        }
    }

    private IEnumerator ChooseDir()
    {
        chooseDir = true;
        yield return new WaitForSeconds(Random.Range(1.5f, 3f));
        randomDir = new Vector3(0, 0, Random.Range(0, 360));
        //Aplicar a rotacao para ele dar wander // Quaternions are used to represent rotations.
        Quaternion nextRotation = Quaternion.Euler(randomDir);
        transform.rotation = Quaternion.Lerp(transform.rotation, nextRotation, Random.Range(1f, 3f));
        chooseDir = false;
    }

    void Hunt()
    {
        switch (enemyType)
        {
            case (EnemyType.Melee):
                enemyAI.SetDestination(player.transform.position);
                //transform.position = Vector2.MoveTowards(transform.position, player.transform.position, enemy.speed * Time.deltaTime);
                break;
            case (EnemyType.Contact):
                enemyAI.SetDestination(player.transform.position);
                //transform.position = Vector2.MoveTowards(transform.position, player.transform.position, enemy.speed * Time.deltaTime);
                break;
            case (EnemyType.Ranged):
                if (canAttack)
                {
                    GameObject bullet = Instantiate(bulletPrefab, transform.position, Quaternion.identity) as GameObject;
                    bullet.GetComponent<BulletDeleater>().GetPlayer(player.transform);
                    canAttack = false;
                    Invoke("CanAttack", attackCooldown);
                }
                break;
            case (EnemyType.Both):
                enemyAI.SetDestination(player.transform.position);
                //transform.position = Vector2.MoveTowards(transform.position, player.transform.position, enemy.speed * Time.deltaTime);
                if (canAttack)
                {
                    canAttack = false;
                    GameObject bullet = Instantiate(bulletPrefab, transform.position, Quaternion.identity) as GameObject;
                    bullet.GetComponent<BulletDeleater>().GetPlayer(player.transform);
                    Invoke("CanAttack", attackCooldown);
                }
                break;

        }
    }
    public void CanAttack()
    {
        canAttack = true;
    }
    public void Damage()
    {
        DoorMoveCamera doorMoveCamera = player.GetComponent<DoorMoveCamera>();
        enemy.enemyHP -= StatsController.GetDamage;
        if (enemy.enemyHP <= 0)
        {
            doorMoveCamera.DetectEnemyInCurrentRoom();
            Destroy(gameObject);
        }
    }
    void OnTriggerEnter2D(Collider2D col)
    {
        if (col.tag == "Player")
        {
            if (canDamage)
            {
                StatsController.DamagePlayer(1);
                Debug.Log(StatsController.GetHP);
                StartCoroutine(DamageCooldown());
            }
        }
    }

    private IEnumerator DamageCooldown()
    {
        canDamage = false;
        yield return new WaitForSeconds(dmgInv);
        canDamage = true;
    }

}
