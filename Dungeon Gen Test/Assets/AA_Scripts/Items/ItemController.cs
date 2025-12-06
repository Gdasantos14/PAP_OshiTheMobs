using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Mono.Data.Sqlite;
using System.Data;
using UnityEngine.UI;
using UnityEditor;
using UnityEngine.SceneManagement;
using TMPro;
using System.Globalization;
using System.IO.Pipes;

[System.Serializable]
public class Item
{
    public int id;
    public string name;
    public string description;
    public string changes;
    public Sprite itemImage;
}

public class ItemController : MonoBehaviour
{
    public Item item;
    public float speed;
    public float fireRate;
    public float bulletSize;
    public int healAmount;
    public float lifetime;
    public float damage;
    public float shotSpeed;
    public int luck;
    private float damageMultiplier = 1f, allStatMultiplier = 1f;

    public TMP_Text changesTxt;

    private string bd = "URI=file:./data.db";
    IDbConnection ligacaoBD;
    public void Ligacao()
    {
        ligacaoBD = new SqliteConnection(bd);
        ligacaoBD.Open();
    }

    void Start()
    {
        GetComponent<SpriteRenderer>().sprite = item.itemImage;
        changesTxt = GameObject.FindGameObjectWithTag("Changes").GetComponent<TMP_Text>(); ;
    }


    private void Update()
    {
        ShowInUi();
        ShowInUiShop();
    }

    public void ChangeHP()
    {
        if (StatsController.GetHP != StatsController.GetMaxHP)
        {
            if (StatsController.GetHP + healAmount > StatsController.GetMaxHP)
            {
                StatsController.GetHP = StatsController.GetMaxHP;
            }
            else
            {
                StatsController.GetHP = StatsController.GetHP + healAmount;
            }
        }

    }
    public void ChangeStats()
    {
        Ligacao();
        IDbCommand cmnd = ligacaoBD.CreateCommand();
        cmnd.CommandText = "SELECT * FROM Characters WHERE active = 1";
        IDataReader reader = cmnd.ExecuteReader();
        if (reader[0].ToString() == "1")
        {
            //Query to see item boost
            IDbCommand cmnd2 = ligacaoBD.CreateCommand();
            cmnd2.CommandText = "SELECT * FROM Boosts WHERE boostId = 1";
            IDataReader reader2 = cmnd2.ExecuteReader();
            //Query to see damage boost
            IDbCommand cmnd3 = ligacaoBD.CreateCommand();
            cmnd3.CommandText = "SELECT * FROM Boosts WHERE boostId = 2";
            IDataReader reader3 = cmnd3.ExecuteReader();
            if (reader2[5].ToString() == "1")
            {
                allStatMultiplier = 1.1f;
            }
            if (reader3[5].ToString() == "1")
            {
                damageMultiplier = 1.1f;
            }
        }
        else
        {
            //Query to see item boost
            IDbCommand cmnd2 = ligacaoBD.CreateCommand();
            cmnd2.CommandText = "SELECT * FROM Boosts WHERE boostId = 4";
            IDataReader reader2 = cmnd2.ExecuteReader();
            //Query to see damage boost
            IDbCommand cmnd3 = ligacaoBD.CreateCommand();
            cmnd3.CommandText = "SELECT * FROM Boosts WHERE boostId = 5";
            IDataReader reader3 = cmnd3.ExecuteReader();
            if (reader2[5].ToString() == "1")
            {
                allStatMultiplier = 1.1f;
            }
            if (reader3[5].ToString() == "1")
            {
                damageMultiplier = 1.1f;
            }
        }
        StatsController.GetSpeed = StatsController.GetSpeed + (speed * allStatMultiplier);
        StatsController.GetLifetime = StatsController.GetLifetime + (lifetime * allStatMultiplier);
        StatsController.GetDamage = StatsController.GetDamage + (damage * allStatMultiplier * damageMultiplier);
        StatsController.GetShotSpeed = StatsController.GetShotSpeed + (shotSpeed * allStatMultiplier);
        StatsController.GetFireRate = StatsController.GetFireRate + (fireRate * allStatMultiplier);
        StatsController.GetBulletSize = StatsController.GetBulletSize + (bulletSize * allStatMultiplier);
        StatsController.GetLuck = StatsController.GetLuck + Mathf.RoundToInt((luck * allStatMultiplier));
    }
    // Update is called once per frame
    void OnCollisionEnter(Collision col)
    {
        if (col.gameObject.tag == "Player" && gameObject.tag == "Item")
        {
            GameObject[] gos;
            gos = GameObject.FindGameObjectsWithTag("Item");
            if (gos.Length == 1)
            {
                changesTxt.text = "";
            }
            ChangeHP();
            ChangeStats();
            Destroy(gameObject);
        }

        if (col.gameObject.tag == "Player" && gameObject.tag == "ShopItem")
        {
            if (StatsController.GetCoins >= item.id)
            {
                GameObject[] gos;
                gos = GameObject.FindGameObjectsWithTag("Item");
                if (gos.Length == 1)
                {
                    changesTxt.text = "";
                }
                ChangeHP();
                ChangeStats();
                StatsController.GetCoins -= item.id;
            }
        }

    }

    void ShowInUi()
    {
        bool on = false;
        GameObject player;
        player = GameObject.FindGameObjectWithTag("Player");
        GameObject[] gos;
        gos = GameObject.FindGameObjectsWithTag("Item");
        foreach (GameObject go in gos)
        {
            if (Mathf.Abs(player.transform.position.x - go.transform.position.x) < 60 && Mathf.Abs(player.transform.position.y - go.transform.position.y) < 60)
            {
                on = true;
            }
        }
        if (on)
        {
            changesTxt.text = item.changes;
        }
        else
        {
            changesTxt.text = "";
        }
    }
    void ShowInUiShop()
    {
        bool on = false;
        GameObject player;
        player = GameObject.FindGameObjectWithTag("Player");
        GameObject[] gos;
        gos = GameObject.FindGameObjectsWithTag("ShopItem");
        foreach (GameObject go in gos)
        {
            if (Mathf.Abs(player.transform.position.x - go.transform.position.x) < 60 && Mathf.Abs(player.transform.position.y - go.transform.position.y) < 60)
            {
                on = true;
            }
        }
        if (on)
        {
            changesTxt.text = item.changes;
        }
        else
        {
            changesTxt.text = "";
        }
    }
}