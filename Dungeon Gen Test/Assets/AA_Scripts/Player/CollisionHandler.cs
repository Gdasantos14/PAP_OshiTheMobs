using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Globalization;
using System.IO.Pipes;
using UnityEngine.SceneManagement;
using Mono.Data.Sqlite;
using System.Data;

public class CollisionHandler : MonoBehaviour
{
    public TMP_Text bombsTxt;
    public TMP_Text keysTxt;
    public TMP_Text coinsTxt;
    public TMP_Text damageTxt;
    public TMP_Text speedTxt;
    public TMP_Text rangeTxt;
    public TMP_Text fireRateTxt;
    public TMP_Text bulletSizeTxt;
    public TMP_Text shotSpeedTxt;
    public TMP_Text LuckTxt;
    public GameObject CompletedScreen;
    public GameObject DeadScreen;
    private string bd = "URI=file:./data.db";
    IDbConnection ligacaoBD;

    public void Ligacao()
    {
        ligacaoBD = new SqliteConnection(bd);
        ligacaoBD.Open();
    }

    private void LateUpdate()
    {
        float largeNumber = StatsController.GetSpeed;
        int roundedSpedd = Mathf.RoundToInt(largeNumber / 1000);
        coinsTxt.text = StatsController.GetCoins.ToString();
        bombsTxt.text = StatsController.GetBombs.ToString();
        keysTxt.text = StatsController.GetKeys.ToString();
        damageTxt.text = StatsController.GetDamage.ToString();
        speedTxt.text = roundedSpedd.ToString();
        rangeTxt.text = StatsController.GetLifetime.ToString();
        fireRateTxt.text = StatsController.GetFireRate.ToString();
        bulletSizeTxt.text = StatsController.GetBulletSize.ToString();
        shotSpeedTxt.text = StatsController.GetShotSpeed.ToString();
        LuckTxt.text = StatsController.GetLuck.ToString();
        if (StatsController.GetHP <= 0)
        {
            Time.timeScale = 0;
            DeadScreen.SetActive(true);
        }
    }

    public void Regressar()
    {
        SceneManager.LoadScene(1);
    }
    private void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.tag == "Coin")
        {
            StatsController.GetCoins = StatsController.GetCoins + 1;
            coinsTxt.text = StatsController.GetCoins.ToString();
            Destroy(other.gameObject);
        }
        if (other.gameObject.tag == "Bomb")
        {
            StatsController.GetBombs = StatsController.GetBombs + 1;
            if (StatsController.GetBombs == 3)
            {
                Ligacao();
                IDbCommand cmnd = ligacaoBD.CreateCommand();
                cmnd.CommandText = "UPDATE Characters SET state = 1 WHERE charId = 1";
                IDataReader reader1 = cmnd.ExecuteReader();
                Debug.Log("Botan was Unlocked");
            }
            bombsTxt.text = StatsController.GetBombs.ToString();
            Destroy(other.gameObject);
        }
        if (other.gameObject.tag == "Key")
        {
            StatsController.GetKeys = StatsController.GetKeys + 1;
            keysTxt.text = StatsController.GetKeys.ToString();
            Destroy(other.gameObject);
        }
        if (other.gameObject.tag == "Diamond")
        {
            StatsController.GetDiamonds = StatsController.GetDiamonds + 1;
            Destroy(other.gameObject);
        }

        if (other.gameObject.tag == "trapDoor")
        {
            if (SceneManager.GetActiveScene().buildIndex == 2)
            {
                SceneManager.LoadScene(1);
            }
            else
            if (SceneManager.GetActiveScene().buildIndex == 3)
            {
                if (StatsController.GetHP > 5)
                {
                    Ligacao();
                    IDbCommand cmnd = ligacaoBD.CreateCommand();
                    cmnd.CommandText = "UPDATE Characters SET state = 1 WHERE charId = 2";
                    IDataReader reader1 = cmnd.ExecuteReader();
                    Debug.Log("Ame was Unlocked");
                }
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
            }
            else
            {
                if (SceneManager.GetActiveScene().buildIndex == 6)
                {
                    Ligacao();
                    IDbCommand cmnd = ligacaoBD.CreateCommand();
                    cmnd.CommandText = "Select * From Achievements WHERE achId = 1";
                    IDataReader reader1 = cmnd.ExecuteReader();
                    if (reader1[3].ToString() == "0")
                    {
                        IDbCommand cmndDia = ligacaoBD.CreateCommand();
                        cmndDia.CommandText = "SELECT * FROM Jogador";
                        IDataReader reader = cmndDia.ExecuteReader();
                        string diamond = reader[2].ToString();
                        int numberDiamonds;
                        numberDiamonds = int.Parse(diamond);
                        numberDiamonds += 100;
                        IDbCommand cmnd2 = ligacaoBD.CreateCommand();
                        cmnd2.CommandText = "UPDATE Achievements SET state = 1 WHERE achId = 1";
                        IDataReader reader2 = cmnd2.ExecuteReader();
                        IDbCommand cmnd3 = ligacaoBD.CreateCommand();
                        cmnd3.CommandText = "UPDATE Jogador SET diamonds = " + numberDiamonds.ToString();
                        IDataReader reader3 = cmnd3.ExecuteReader();
                        CompletedScreen.SetActive(true);
                        Time.timeScale = 0;
                    }
                    else
                    {
                        CompletedScreen.SetActive(true);
                        Time.timeScale = 0;
                    }
                }
                else
                {
                    CompletedScreen.SetActive(true);
                    Time.timeScale = 0;
                }
            }
        }
        if (other.gameObject.tag == "Hitbox")
        {
            StatsController.DamagePlayer(1);
            if (StatsController.GetHP <= 0)
            {
                Time.timeScale = 0;
                DeadScreen.SetActive(true);
            }
        }
        if (other.gameObject.tag == "Tako")
        {
            StatsController.DamagePlayer(1);
            if (StatsController.GetHP <= 0)
            {
                Time.timeScale = 0;
                DeadScreen.SetActive(true);
            }
        }
    }
}
