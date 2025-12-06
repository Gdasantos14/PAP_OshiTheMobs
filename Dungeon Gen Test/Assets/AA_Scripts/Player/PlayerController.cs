using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Mono.Data.Sqlite;
using System.Data;
using UnityEngine.UI;
using UnityEditor;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    float moveX = 0f;
    float moveY = 0f;
    private float playerSpeed;
    Rigidbody rb;
    public GameObject bulletPrefab;
    public GameObject Bomb;

    private float bulletSpeed;
    private float lastFire;
    private float fireDelay = StatsController.GetFireRate;


    private string bd = "URI=file:./data.db";
    IDbConnection ligacaoBD;
    Sprite Ame;
    Sprite Botan;
    SpriteRenderer spriteRenderer;
    Animator animator;
    public void Ligacao()
    {
        ligacaoBD = new SqliteConnection(bd);
        ligacaoBD.Open();
    }

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }
    void Update()
    {

        fireDelay = StatsController.GetFireRate;
        playerSpeed = StatsController.GetSpeed;
        bulletSpeed = StatsController.GetShotSpeed;
        moveX = 0f;
        moveY = 0f;
        Walk();
        //Disparar
        float shootHor = Input.GetAxis("H_Bullet");
        float shootVert = Input.GetAxis("V_Bullet");
        if ((shootHor != 0 || shootVert != 0) && Time.time > lastFire + fireDelay)
        {
            Shoot(shootHor, shootVert);
            lastFire = Time.time;
        }
        UseBomb();
    }
    void UseBomb()
    {
        if (Input.GetKeyDown(KeyCode.E) && StatsController.GetBombs > 0)
        {
            StatsController.GetBombs -= 1;
            GameObject bullet = Instantiate(Bomb, transform.position, transform.rotation) as GameObject;
        }
    }
    void Walk()
    {
        if (Input.GetKey(KeyCode.W))
        {
            moveY = +1f;
        }

        if (Input.GetKey(KeyCode.S))
        {
            moveY = -1f;
        }

        if (Input.GetKey(KeyCode.D))
        {
            moveX = +1f;
        }

        if (Input.GetKey(KeyCode.A))
        {
            moveX = -1f;
        }
        Vector2 movePlayer = new Vector2(moveX, moveY).normalized;
        rb.AddForce(movePlayer * playerSpeed * Time.deltaTime);
    }
    void Shoot(float x, float y)
    {
        Vector3 bulletSpawn = new Vector3(transform.position.x, transform.position.y, -1);
        GameObject bullet = Instantiate(bulletPrefab, bulletSpawn, transform.rotation) as GameObject;
        bullet.GetComponent<Rigidbody>().velocity = new Vector2(
            (x < 0) ? Mathf.Floor(x) * bulletSpeed + moveX * 80f : Mathf.Ceil(x) * bulletSpeed + moveX * 80f,
            (y < 0) ? Mathf.Floor(y) * bulletSpeed + moveY * 40f : Mathf.Ceil(y) * bulletSpeed + moveY * 40f
        );
    }
}
