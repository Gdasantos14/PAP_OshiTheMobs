using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using UnityEngine.SceneManagement;
using Mono.Data.Sqlite;
using System.Data;


public class PauseMenu : MonoBehaviour
{

    private string bd = "URI=file:./data.db";
    IDbConnection ligacaoBD;


    bool paused = false;
    public GameObject pauseMenu;


    public void Ligacao()
    {
        ligacaoBD = new SqliteConnection(bd);
        ligacaoBD.Open();
    }

    private void Start()
    {
        Time.timeScale = 1;
        Ligacao();
        IDbCommand cmnd = ligacaoBD.CreateCommand();
        try
        {
            cmnd.CommandText = "SELECT * FROM Temp";
            IDataReader reader = cmnd.ExecuteReader();
            string coins = reader[1].ToString();
            StatsController.GetCoins = int.Parse(coins);
            Debug.Log("Chegou ao 1");
            string diamonds = reader[2].ToString();
            StatsController.GetDiamonds = int.Parse(diamonds);
            Debug.Log("Chegou ao 2");
            string keys = reader[3].ToString();
            StatsController.GetKeys = int.Parse(keys);
            Debug.Log("Chegou ao 3");
            string bombs = reader[4].ToString();
            StatsController.GetCoins = int.Parse(bombs);
            Debug.Log("Chegou ao 4");
            string maxHp = reader[5].ToString();
            StatsController.GetMaxHP = int.Parse(maxHp);
            Debug.Log("Chegou ao 5");
            string hp = reader[6].ToString();
            StatsController.GetHP = int.Parse(hp);
            Debug.Log("Chegou ao 6");
            string bulletLifeTime = reader[7].ToString();
            Debug.Log("Chegou ao 6.5");
            StatsController.GetLifetime = float.Parse(bulletLifeTime);
            Debug.Log("Chegou ao 7");
            string fireRate = reader[8].ToString();
            StatsController.GetFireRate = float.Parse(fireRate);
            Debug.Log("Chegou ao 8");
            string bulletSize = reader[9].ToString();
            StatsController.GetBulletSize = float.Parse(bulletSize);
            Debug.Log("Chegou ao 9");
            string shotSpeed = reader[10].ToString();
            StatsController.GetShotSpeed = float.Parse(shotSpeed);
            Debug.Log("Chegou ao 10");
            string damage = reader[11].ToString();
            StatsController.GetDamage = float.Parse(damage);
            Debug.Log("Chegou ao 11");
            string luck = reader[12].ToString();
            StatsController.GetLuck = int.Parse(luck);
            Debug.Log("Chegou ao 12");
            ligacaoBD.Close();
            Ligacao();
            IDbCommand cmnd2 = ligacaoBD.CreateCommand();
            cmnd2.CommandText = "DROP TABLE IF EXISTS Temp";
            IDataReader reader2 = cmnd2.ExecuteReader();
            Debug.Log("Passou tudo");
        }
        catch (System.Exception)
        {
            Debug.Log("Não ha tabela Temp");
        }
    }
    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F) && !paused)
        {
            pauseMenu.SetActive(true);
            Time.timeScale = 0;
            paused = true;
        }
        if (paused)
        {
            pauseMenu.SetActive(true);
            if (Input.GetKeyDown(KeyCode.G))
            {
                paused = false;
                Time.timeScale = 1;
            }
        }
        else
        {
            pauseMenu.SetActive(false);
        }
    }

    public void Unpause()
    {
        paused = false;
        Time.timeScale = 1;
    }

    public void ReturnToLobby()
    {
        SceneManager.LoadScene(1);
    }
    public void Sair()
    {
        criarData();
        inserirDados();
        QuitGame();
    }

    public void criarData()
    {
        Ligacao();
        IDbCommand cmnd = ligacaoBD.CreateCommand();
        string q_criarTabelas = "CREATE TABLE IF NOT EXISTS Temp " +
            "(floor INTEGER, coins INTEGER, diamonds INTEGER, " +
            "keys INTEGER, bombs INTEGER, maxHp INTEGER, currentHp INTEGER, bulletLifeTime REAL, fireRate REAL, " +
            "bulletSize REAL, shotSpeed REAL, damage REAL, luck INTEGER);";

        cmnd.CommandText = q_criarTabelas;
        cmnd.ExecuteReader();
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
    }

    void QuitGame()
    {

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
         Application.Quit();
#endif
    }
}
