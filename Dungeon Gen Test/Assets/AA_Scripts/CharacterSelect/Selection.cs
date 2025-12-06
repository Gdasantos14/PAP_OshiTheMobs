using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Mono.Data.Sqlite;
using System.Data;
using UnityEngine.UI;
using UnityEditor;
using UnityEngine.SceneManagement;

public class Selection : MonoBehaviour
{
    float[] botanStats = { 3.5f, 80000f, 1.5f, 0.8f, 7f, 200f, 0f };
    float[] ameStats = { 3.5f, 80000000f, 1.5f, 0.8f, 7f, 200f, 0f };

    [SerializeField]
    GameObject botan, ame;
    private string bd = "URI=file:./data.db";
    IDbConnection ligacaoBD;
    public void Ligacao()
    {
        ligacaoBD = new SqliteConnection(bd);
        ligacaoBD.Open();
    }
    public GameObject NotAvailable;
    public GameObject AmeUnlock;
    public GameObject botanUnlock;
    public CharacterStats[] talents;
    public Transform spot;
    private List<GameObject> chars;
    private int currentChar = 0;
    // Start is called before the first frame update
    void Start()
    {
        chars = new List<GameObject>();
        foreach (var CharacterStats in talents)
        {
            GameObject obj = Instantiate(CharacterStats.character, spot.position, Quaternion.identity);
            obj.SetActive(false);
            obj.transform.SetParent(spot);
            chars.Add(obj);
            ShowCharFromList();
        }
    }


    public void OnClickPrevious()
    {
        chars[currentChar].SetActive(false);
        if (currentChar == 0)
        {
            currentChar = chars.Count - 1;
        }
        else
        {
            currentChar--;
        }
        ShowCharFromList();
    }


    public void OnClickNext()
    {
        chars[currentChar].SetActive(false);
        if (currentChar < chars.Count - 1)
        {
            currentChar++;
        }
        else
        {
            currentChar = 0;
        }
        ShowCharFromList();
    }
    public void OnClickSelect()
    {
        GameObject player;
        player = GameObject.FindGameObjectWithTag("Player");
        Vector3 spawnPos = player.transform.position;
        if (currentChar == 0)
        {
            GameObject shishiro = Instantiate(botan, spawnPos, Quaternion.identity);
            Destroy(player);
            Ligacao();
            IDbCommand cmnd = ligacaoBD.CreateCommand();
            cmnd.CommandText = "UPDATE Characters SET active = 1 WHERE charId = 1";
            IDataReader reader = cmnd.ExecuteReader();
            IDbCommand cmnd2 = ligacaoBD.CreateCommand();
            cmnd2.CommandText = "UPDATE Characters SET active = 0 WHERE charId = 2";
            IDataReader reader2 = cmnd2.ExecuteReader();
            StatsController.GetDamage = botanStats[0];
            StatsController.GetSpeed = botanStats[1];
            StatsController.GetLifetime = botanStats[2];
            StatsController.GetFireRate = botanStats[3];
            StatsController.GetBulletSize = botanStats[4];
            StatsController.GetShotSpeed = botanStats[5];
            StatsController.GetLuck = (int)botanStats[6];
        }
        else
        {
            GameObject amelia = Instantiate(ame, spawnPos, Quaternion.identity);
            Destroy(player);
            Ligacao();
            IDbCommand cmnd = ligacaoBD.CreateCommand();
            cmnd.CommandText = "UPDATE Characters SET active = 1 WHERE charId = 2";
            IDataReader reader = cmnd.ExecuteReader();
            ligacaoBD.Close();
            Ligacao();
            IDbCommand cmnd2 = ligacaoBD.CreateCommand();
            cmnd2.CommandText = "UPDATE Characters SET active = 0 WHERE charId = 1";
            IDataReader reader2 = cmnd2.ExecuteReader();
            StatsController.GetDamage = ameStats[0];
            StatsController.GetSpeed = ameStats[1];
            StatsController.GetLifetime = ameStats[2];
            StatsController.GetFireRate = ameStats[3];
            StatsController.GetBulletSize = ameStats[4];
            StatsController.GetShotSpeed = ameStats[5];
            StatsController.GetLuck = (int)ameStats[6];
        }
    }

    void ShowCharFromList()
    {
        int currentTemp = currentChar + 1;
        string currentString = currentTemp.ToString();
        Ligacao();
        IDbCommand cmnd = ligacaoBD.CreateCommand();
        cmnd.CommandText = "SELECT * FROM Characters WHERE charId = " + currentString;
        IDataReader reader = cmnd.ExecuteReader();
        if (reader[2].ToString() == "0")
        {
            if (currentTemp == 1)
            {
                botanUnlock.SetActive(true);
                AmeUnlock.SetActive(false);
            }
            else
            {
                botanUnlock.SetActive(false);
                AmeUnlock.SetActive(true);

            }
            NotAvailable.SetActive(true);
        }
        else
        {
            botanUnlock.SetActive(false);
            AmeUnlock.SetActive(false);
            NotAvailable.SetActive(false);
        }
        chars[currentChar].SetActive(true);
    }
}
