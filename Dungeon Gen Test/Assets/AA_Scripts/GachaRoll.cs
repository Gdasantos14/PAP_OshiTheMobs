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
public class GachaRoll : MonoBehaviour
{
    bool dropped = false;
    public TMP_Text charTxt;
    public TMP_Text boostTxt;
    public TMP_Text diamondsTxt;
    public GameObject allTXt;
    private string bd = "URI=file:./data.db";
    IDbConnection ligacaoBD;
    int numberDiamonds;
    private void Start()
    {
        Ligacao();
        IDbCommand cmndDia = ligacaoBD.CreateCommand();
        cmndDia.CommandText = "SELECT diamonds FROM Jogador";
        IDataReader reader = cmndDia.ExecuteReader();
        string diamond = reader[0].ToString();
        diamondsTxt.text = diamond;
        numberDiamonds = int.Parse(diamond);
        if (numberDiamonds >= 50)
        {
            btnGacha.enabled = true;
        }
        else
        {
            btnGacha.enabled = false;
        }
    }
    public Button btnGacha;
    public void Ligacao()
    {
        ligacaoBD = new SqliteConnection(bd);
        ligacaoBD.Open();
    }

    public void Roll()
    {

        Ligacao();
        int character = UnityEngine.Random.Range(1, 3);
        int chance = UnityEngine.Random.Range(1, 101);
        IDbCommand cmnd = ligacaoBD.CreateCommand();
        cmnd.CommandText = "SELECT COUNT(*) FROM Boosts WHERE state = 0";
        IDataReader reader = cmnd.ExecuteReader();
        if (reader[0].ToString() == "0")
        {
            allTXt.SetActive(true);
            dropped = true;
        }
        else
        {
            numberDiamonds -= 50;
            IDbCommand cmndUpdateDia = ligacaoBD.CreateCommand();
            cmndUpdateDia.CommandText = "UPDATE Jogador SET diamonds = " + numberDiamonds;
            IDataReader readerDia = cmndUpdateDia.ExecuteReader();
            if ((chance > 40) && character == 1)
            {
                IDbCommand cmnd2 = ligacaoBD.CreateCommand();
                cmnd2.CommandText = "SELECT * FROM Boosts WHERE boostId = 3";
                IDataReader reader2 = cmnd2.ExecuteReader();
                if (reader2[5].ToString() == "0")
                {
                    dropped = true;
                    charTxt.text = "Shishiro Botan recebeu um Boost!";
                    boostTxt.text = reader2[2].ToString();
                    IDbCommand cmndUpdate = ligacaoBD.CreateCommand();
                    cmndUpdate.CommandText = "UPDATE boosts SET state = 1 WHERE boostId = 3";
                    IDataReader reader3 = cmndUpdate.ExecuteReader();
                }
            }
            else
            {
                if ((chance <= 40 && chance > 15) || !dropped)
                {
                    IDbCommand cmnd3 = ligacaoBD.CreateCommand();
                    cmnd3.CommandText = "SELECT * FROM Boosts WHERE boostId = 2";
                    IDataReader reader2 = cmnd3.ExecuteReader();
                    if (reader2[5].ToString() == "0")
                    {
                        dropped = true;
                        charTxt.text = "Shishiro Botan recebeu um Boost!";
                        boostTxt.text = reader2[2].ToString();
                        IDbCommand cmndUpdate = ligacaoBD.CreateCommand();
                        cmndUpdate.CommandText = "UPDATE boosts SET state = 1 WHERE boostId = 2";
                        IDataReader reader3 = cmndUpdate.ExecuteReader();
                    }
                }
                else
                if (!dropped)
                {
                    IDbCommand cmnd4 = ligacaoBD.CreateCommand();
                    cmnd4.CommandText = "SELECT * FROM Boosts WHERE boostId = 1";
                    IDataReader reader2 = cmnd4.ExecuteReader();
                    if (reader2[5].ToString() == "0")
                    {
                        dropped = true;
                        charTxt.text = "Shishiro Botan recebeu um Boost!";
                        boostTxt.text = reader2[2].ToString();
                        IDbCommand cmndUpdate = ligacaoBD.CreateCommand();
                        cmndUpdate.CommandText = "UPDATE boosts SET state = 1 WHERE boostId = 1";
                        IDataReader reader3 = cmndUpdate.ExecuteReader();
                    }
                }
            }

            if ((chance <= 100 && chance > 40) && character == 2)
            {
                IDbCommand cmnd5 = ligacaoBD.CreateCommand();
                cmnd5.CommandText = "SELECT * FROM Boosts WHERE boostId = 6";
                IDataReader reader2 = cmnd5.ExecuteReader();
                if (reader2[5].ToString() == "0")
                {
                    dropped = true;
                    charTxt.text = "Amelia Watson recebeu um Boost!";
                    boostTxt.text = reader2[2].ToString();
                    IDbCommand cmndUpdate = ligacaoBD.CreateCommand();
                    cmndUpdate.CommandText = "UPDATE boosts SET state = 1 WHERE boostId = 6";
                    IDataReader reader3 = cmndUpdate.ExecuteReader();
                }
            }
            else
            {
                if ((chance > 15 && chance <= 40) || !dropped)
                {
                    IDbCommand cmnd6 = ligacaoBD.CreateCommand();
                    cmnd6.CommandText = "SELECT * FROM Boosts WHERE boostId = 5";
                    IDataReader reader2 = cmnd6.ExecuteReader();
                    if (reader2[5].ToString() == "0")
                    {
                        dropped = true;
                        charTxt.text = "Amelia Watson recebeu um Boost!";
                        boostTxt.text = reader2[2].ToString();
                        IDbCommand cmndUpdate = ligacaoBD.CreateCommand();
                        cmndUpdate.CommandText = "UPDATE boosts SET state = 1 WHERE boostId = 5";
                        IDataReader reader3 = cmndUpdate.ExecuteReader();
                    }
                }
                else
                if (!dropped)
                {
                    IDbCommand cmnd7 = ligacaoBD.CreateCommand();
                    cmnd7.CommandText = "SELECT * FROM Boosts WHERE boostId = 4";
                    IDataReader reader2 = cmnd7.ExecuteReader();
                    if (reader2[5].ToString() == "0")
                    {
                        dropped = true;
                        charTxt.text = "Amelia Watson recebeu um Boost!";
                        boostTxt.text = reader2[2].ToString();
                        IDbCommand cmndUpdate = ligacaoBD.CreateCommand();
                        cmndUpdate.CommandText = "UPDATE boosts SET state = 1 WHERE boostId = 4";
                        IDataReader reader3 = cmndUpdate.ExecuteReader();
                    }
                }
            }
        }
        if (!dropped)
        {
            if (character == 1)
            {
                character = 2;
            }
            {
                character = 1;
            }

            if ((chance <= 100 && chance > 40) && character == 1)
            {
                IDbCommand cmnd8 = ligacaoBD.CreateCommand();
                cmnd8.CommandText = "SELECT * FROM Boosts WHERE boostId = 3";
                IDataReader reader2 = cmnd8.ExecuteReader();
                if (reader2[5].ToString() == "0")
                {
                    dropped = true;
                    charTxt.text = "Shishiro Botan recebeu um Boost!";
                    boostTxt.text = reader2[2].ToString();
                    IDbCommand cmndUpdate = ligacaoBD.CreateCommand();
                    cmndUpdate.CommandText = "UPDATE boosts SET state = 1 WHERE boostId = 3";
                    IDataReader reader3 = cmndUpdate.ExecuteReader();
                }
            }
            else
            {
                if ((chance > 15 && chance <= 40) || !dropped)
                {
                    IDbCommand cmnd9 = ligacaoBD.CreateCommand();
                    cmnd9.CommandText = "SELECT * FROM Boosts WHERE boostId = 2";
                    IDataReader reader2 = cmnd9.ExecuteReader();
                    if (reader2[5].ToString() == "0")
                    {
                        dropped = true;
                        charTxt.text = "Shishiro Botan recebeu um Boost!";
                        boostTxt.text = reader2[2].ToString();
                        IDbCommand cmndUpdate = ligacaoBD.CreateCommand();
                        cmndUpdate.CommandText = "UPDATE boosts SET state = 1 WHERE boostId = 2";
                        IDataReader reader3 = cmndUpdate.ExecuteReader();
                    }
                }
                else
                if (!dropped)
                {
                    IDbCommand cmnd10 = ligacaoBD.CreateCommand();
                    cmnd10.CommandText = "SELECT * FROM Boosts WHERE boostId = 1";
                    IDataReader reader2 = cmnd10.ExecuteReader();
                    if (reader2[5].ToString() == "0")
                    {
                        dropped = true;
                        charTxt.text = "Shishiro Botan recebeu um Boost!";
                        boostTxt.text = reader2[2].ToString();
                        IDbCommand cmndUpdate = ligacaoBD.CreateCommand();
                        cmndUpdate.CommandText = "UPDATE boosts SET state = 1 WHERE boostId = 1";
                        IDataReader reader3 = cmndUpdate.ExecuteReader();
                    }
                }
            }

            if ((chance <= 100 && chance > 40) && character == 2)
            {
                IDbCommand cmnd11 = ligacaoBD.CreateCommand();
                cmnd11.CommandText = "SELECT * FROM Boosts WHERE boostId = 6";
                IDataReader reader2 = cmnd11.ExecuteReader();
                if (reader2[5].ToString() == "0")
                {
                    dropped = true;
                    charTxt.text = "Amelia Watson recebeu um Boost!";
                    boostTxt.text = reader2[2].ToString();
                    IDbCommand cmndUpdate = ligacaoBD.CreateCommand();
                    cmndUpdate.CommandText = "UPDATE boosts SET state = 1 WHERE boostId = 6";
                    IDataReader reader3 = cmndUpdate.ExecuteReader();
                }
            }
            else
            {
                if ((chance > 15 && chance <= 40) || !dropped)
                {
                    IDbCommand cmnd12 = ligacaoBD.CreateCommand();
                    cmnd12.CommandText = "SELECT * FROM Boosts WHERE boostId = 5";
                    IDataReader reader2 = cmnd12.ExecuteReader();
                    if (reader2[5].ToString() == "0")
                    {
                        dropped = true;
                        charTxt.text = "Amelia Watson recebeu um Boost!";
                        boostTxt.text = reader2[2].ToString();
                        IDbCommand cmndUpdate = ligacaoBD.CreateCommand();
                        cmndUpdate.CommandText = "UPDATE boosts SET state = 1 WHERE boostId = 5";
                        IDataReader reader3 = cmndUpdate.ExecuteReader();
                    }
                }
                else
                if (!dropped)
                {
                    IDbCommand cmnd13 = ligacaoBD.CreateCommand();
                    cmnd13.CommandText = "SELECT * FROM Boosts WHERE boostId = 4";
                    IDataReader reader2 = cmnd13.ExecuteReader();
                    if (reader2[5].ToString() == "0")
                    {
                        dropped = true;
                        charTxt.text = "Amelia Watson recebeu um Boost!";
                        boostTxt.text = reader2[2].ToString();
                        IDbCommand cmndUpdate = ligacaoBD.CreateCommand();
                        cmndUpdate.CommandText = "UPDATE boosts SET state = 1 WHERE boostId = 4";
                        IDataReader reader3 = cmndUpdate.ExecuteReader();
                    }
                }
                else
                {
                    Debug.Log("COMO???");
                }
            }
        }
        diamondsTxt.text = numberDiamonds.ToString();
        if (numberDiamonds >= 50)
        {
            btnGacha.enabled = true;
        }
        else
        {
            btnGacha.enabled = false;
        }
    }
}
