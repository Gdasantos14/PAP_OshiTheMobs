using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Mono.Data.Sqlite;
using System.Data;
using UnityEngine.UI;
using UnityEditor;
using UnityEngine.SceneManagement;
public class DbForScene : MonoBehaviour
{

    public GameObject StartEnd;
    private string bd = "URI=file:./data.db";
    IDbConnection ligacaoBD;
    public InputField username;


    public void Ligacao()
    {
        ligacaoBD = new SqliteConnection(bd);
        ligacaoBD.Open();
    }
    public void CriarDB()
    {
        Ligacao();
        IDbCommand cmnd = ligacaoBD.CreateCommand();

        string q_criarTabelas = "CREATE TABLE  IF NOT EXISTS Jogador " +
            "(codJogador INTEGER PRIMARY KEY AUTOINCREMENT, username VARCHAR(30), diamonds INTEGER);";
        cmnd.CommandText = q_criarTabelas;
        cmnd.ExecuteReader();
        ligacaoBD.Close();
    }

    public void inserirDados()
    {
        Ligacao();
        IDbCommand cmnd = ligacaoBD.CreateCommand();
        cmnd.CommandText = "INSERT INTO Jogador (username, diamonds) VALUES (@username, @diamonds)";
        cmnd.Parameters.Add(new SqliteParameter("@username", username.text));
        cmnd.Parameters.Add(new SqliteParameter("@diamonds", 150));
        cmnd.ExecuteNonQuery();
        ligacaoBD.Close();
        StartEnd.SetActive(true);
    }
    public string GetUsername()
    {
        Ligacao();
        IDbCommand cmnd = ligacaoBD.CreateCommand();
        cmnd.CommandText = "SELECT username FROM Jogador";
        IDataReader reader = cmnd.ExecuteReader();
        string username = reader[0].ToString();
        ligacaoBD.Close();
        return username;
    }
}
