using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Mono.Data.Sqlite;
using System.Data;
using UnityEngine.UI;
using UnityEditor;
using UnityEngine.SceneManagement;
public class SaveWhenExit : MonoBehaviour
{
    // private void OnDisable()
    // {
    //     // Code to execute when the script/component is disabled
    //     criarData();
    //     inserirDados();
    // }
    private string bd = "URI=file:./data.db";
    IDbConnection ligacaoBD;
    public void Ligacao()
    {
        ligacaoBD = new SqliteConnection(bd);
        ligacaoBD.Open();
    }


    public void GetDados()
    {
        Ligacao();
        IDbCommand cmnd = ligacaoBD.CreateCommand();
        try
        {
            cmnd.CommandText = "SELECT * FROM Temp";
            IDataReader reader = cmnd.ExecuteReader();
            string coins = reader[1].ToString();
            StatsController.GetCoins = int.Parse(coins);
            string keys = reader[2].ToString();
            StatsController.GetKeys = int.Parse(keys);
            string bombs = reader[3].ToString();
            StatsController.GetCoins = int.Parse(bombs);
            string maxHp = reader[4].ToString();
            StatsController.GetMaxHP = int.Parse(maxHp);
            string hp = reader[5].ToString();
            StatsController.GetHP = int.Parse(hp);
            string bulletLifeTime = reader[6].ToString();
            StatsController.GetLifetime = int.Parse(bulletLifeTime);
            string fireRate = reader[7].ToString();
            StatsController.GetFireRate = int.Parse(fireRate);
            string bulletSize = reader[8].ToString();
            StatsController.GetBulletSize = int.Parse(bulletSize);
            string shotSpeed = reader[9].ToString();
            StatsController.GetShotSpeed = int.Parse(shotSpeed);
            string damage = reader[10].ToString();
            StatsController.GetDamage = int.Parse(damage);
            string luck = reader[11].ToString();
            StatsController.GetLuck = int.Parse(luck);
        }
        catch (System.Exception)
        {
            Debug.Log("Não ha tabela Temp");
        }
    }

    private void Start()
    {
        GetDados();
    }
    public void criarData()
    {
        Ligacao();
        IDbCommand cmnd = ligacaoBD.CreateCommand();
        string q_criarTabelas = "CREATE TABLE Temp " +
            "(floor INTEGER , coins INTEGER, , diamonds INTEGER, " +
            "keys INTEGER, bombs INTEGER, maxHp INTEGER, currentHp INTEGER, bulletLifeTime REAL, fireRate REAL, " +
            "bulletSize REAL, shotSpeed REAL, damage REAL, luck INTEGER);";

        cmnd.CommandText = q_criarTabelas;
        cmnd.ExecuteReader();
        ligacaoBD.Close();
    }

    public void inserirDados()
    {
        Ligacao();
        IDbCommand cmnd = ligacaoBD.CreateCommand();
        cmnd.CommandText = "INSERT INTO Temp (floor, coins, diamonds, keys, bombs, maxHP, currentHp, bulletLifeTime, fireRate, bulletSize, shotSpeed, damage, luck) " +
        "VALUES (@floor, @coins, @diamonds, @keys, @bombs, @maxHP, @currentHp, @bulletLifeTime, @fireRate, @bulletSize, @shotSpeed, @damage, @luck)";
        cmnd.Parameters.Add(new SqliteParameter("@floor", SceneManager.GetActiveScene().buildIndex));
        cmnd.Parameters.Add(new SqliteParameter("@coins", StatsController.GetCoins));
        cmnd.Parameters.Add(new SqliteParameter("@diamonds", StatsController.GetDiamonds));
        cmnd.Parameters.Add(new SqliteParameter("@keys", StatsController.GetKeys));
        cmnd.Parameters.Add(new SqliteParameter("@bombs", StatsController.GetBombs));
        cmnd.Parameters.Add(new SqliteParameter("@maxHp", StatsController.GetMaxHP));
        cmnd.Parameters.Add(new SqliteParameter("@currentHp", StatsController.GetHP));
        cmnd.Parameters.Add(new SqliteParameter("@bulletLifeTime", StatsController.GetLifetime));
        cmnd.Parameters.Add(new SqliteParameter("@fireRate", StatsController.GetFireRate));
        cmnd.Parameters.Add(new SqliteParameter("@bulletSize", StatsController.GetBulletSize));
        cmnd.Parameters.Add(new SqliteParameter("@shotSpeed", StatsController.GetShotSpeed));
        cmnd.Parameters.Add(new SqliteParameter("@damage", StatsController.GetDamage));
        cmnd.Parameters.Add(new SqliteParameter("@luck", StatsController.GetLuck));
        cmnd.ExecuteNonQuery();
        ligacaoBD.Close();
    }
}
