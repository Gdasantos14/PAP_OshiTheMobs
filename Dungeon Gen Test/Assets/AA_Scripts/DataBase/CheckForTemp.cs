using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Mono.Data.Sqlite;
using System.Data;
using UnityEngine.UI;
using UnityEditor;
using UnityEngine.SceneManagement;
public class CheckForTemp : MonoBehaviour
{
    private string bd = "URI=file:./data.db";
    IDbConnection ligacaoBD;
    public void Ligacao()
    {
        ligacaoBD = new SqliteConnection(bd);
        ligacaoBD.Open();
    }

    public void FirstTime()
    {
        Ligacao();
        IDbCommand cmnd = ligacaoBD.CreateCommand();
        try
        {
            cmnd.CommandText = "SELECT * FROM Jogador";
            IDataReader reader = cmnd.ExecuteReader();
            string scene = reader[0].ToString();
        }
        catch (System.Exception)
        {
            //Dar Load a cutscene
        }
    }

    public void GetDados()
    {
        Ligacao();
        IDbCommand cmnd = ligacaoBD.CreateCommand();
        try
        {
            cmnd.CommandText = "SELECT * FROM Temp";
            IDataReader reader = cmnd.ExecuteReader();
            string scene = reader[0].ToString();
            int number = int.Parse(scene);
            SceneManager.LoadScene(number);
        }
        catch (System.Exception)
        {
            Debug.Log("ERRO NA QUERY");
        }
    }
    // Start is called before the first frame update
    void Start()
    {
        if (Input.anyKeyDown)
        {
            FirstTime();
            GetDados();
        }
    }
}
