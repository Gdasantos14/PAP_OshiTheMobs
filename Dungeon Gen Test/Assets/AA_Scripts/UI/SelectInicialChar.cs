using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Mono.Data.Sqlite;
using System.Data;
using UnityEngine.UI;
using UnityEditor;
using UnityEngine.SceneManagement;

public class SelectInicialChar : MonoBehaviour
{

    public GameObject Botan;
    public GameObject Ame;
    private string bd = "URI=file:./data.db";
    IDbConnection ligacaoBD;
    public void Ligacao()
    {
        ligacaoBD = new SqliteConnection(bd);
        ligacaoBD.Open();
    }

    private void Start()
    {
        Ligacao();
        IDbCommand cmnd = ligacaoBD.CreateCommand();
        cmnd.CommandText = "SELECT * FROM Characters WHERE active = 1";
        IDataReader reader = cmnd.ExecuteReader();
        if (reader[0].ToString() == "1")
        {
            Vector3 spawnPosition = new Vector3(0, 0, -1);
            Instantiate(Botan, spawnPosition, Quaternion.Euler(0f, 0f, 0f));
        }
        else
        {
            Vector3 spawnPosition = new Vector3(0, 0, -1);
            Instantiate(Ame, spawnPosition, Quaternion.Euler(0f, 0f, 0f));
        }
    }
}
