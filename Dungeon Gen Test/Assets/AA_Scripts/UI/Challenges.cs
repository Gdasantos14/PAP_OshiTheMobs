using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Mono.Data.Sqlite;
using System.Data;
using UnityEngine.UI;
using UnityEditor;
using UnityEngine.SceneManagement;
using TMPro;
public class Challenges : MonoBehaviour
{

    private string bd = "URI=file:./data.db";
    IDbConnection ligacaoBD;
    TMP_Text checkTxt;
    public void Ligacao()
    {
        ligacaoBD = new SqliteConnection(bd);
        ligacaoBD.Open();
    }

    private void Start()
    {

        ShowChecks();
    }
    void ShowChecks()
    {
        Ligacao();

        for (int i = 1; i < 7; i++)
        {
            IDbCommand cmnd = ligacaoBD.CreateCommand();
            cmnd.CommandText = "SELECT * FROM Achievements Where achId = " + i;
            IDataReader reader = cmnd.ExecuteReader();
            GameObject obj = GameObject.Find("Check" + i);
            checkTxt = obj.GetComponent<TextMeshProUGUI>();
            if (reader[3].ToString() == "0")
            {
                checkTxt.text = "X";
            }
            else
            {
                checkTxt.text = "W";
            }
        }
    }

}
