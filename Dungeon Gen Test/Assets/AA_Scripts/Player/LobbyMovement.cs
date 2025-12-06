using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Mono.Data.Sqlite;
using System.Data;
using UnityEngine.UI;
using UnityEditor;

public class LobbyMovement : MonoBehaviour
{
    float[] botanStats = { 3.5f, 80000f, 1.5f, 0.8f, 7f, 200f, 0f };
    float[] ameStats = { 1.75f, 60000f, 1.5f, 0.4f, 7f, 200f, 0f };
    float moveX = 0f;
    float moveY = 0f;
    private float playerSpeed;
    Rigidbody rb;

    private string bd = "URI=file:./data.db";
    IDbConnection ligacaoBD;
    public void Ligacao()
    {
        ligacaoBD = new SqliteConnection(bd);
        ligacaoBD.Open();
    }

    void Start()
    {
        StatsController.GetHP = 5;
        StatsController.GetCoins = 0;
        StatsController.GetBombs = 0;
        StatsController.GetKeys = 0;
        StatsController.GetDiamonds = 0;
        Ligacao();
        IDbCommand cmnd = ligacaoBD.CreateCommand();
        cmnd.CommandText = "SELECT * FROM Characters";
        IDataReader reader = cmnd.ExecuteReader();
        if (reader[3].ToString() == "0")
        {
            StatsController.GetDamage = ameStats[0];
            StatsController.GetSpeed = ameStats[1];
            StatsController.GetLifetime = ameStats[2];
            StatsController.GetFireRate = ameStats[3];
            StatsController.GetBulletSize = ameStats[4];
            StatsController.GetShotSpeed = ameStats[5];
            StatsController.GetLuck = (int)ameStats[6];
        }
        else
        {
            StatsController.GetDamage = botanStats[0];
            StatsController.GetSpeed = botanStats[1];
            StatsController.GetLifetime = botanStats[2];
            StatsController.GetFireRate = botanStats[3];
            StatsController.GetBulletSize = botanStats[4];
            StatsController.GetShotSpeed = botanStats[5];
            StatsController.GetLuck = (int)botanStats[6];
        }
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        playerSpeed = StatsController.GetSpeed;
        moveX = 0f;
        moveY = 0f;
        Walk();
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
    }
}
