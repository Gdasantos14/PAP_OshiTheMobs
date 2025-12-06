using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Globalization;
using Mono.Data.Sqlite;
using System.Data;
using UnityEngine.SceneManagement;

public class UiManager : MonoBehaviour
{
    public GameObject clickScene;
    public GameObject creditsScene;
    public GameObject mainMenu;
    public GameObject setUpMenu;
    public GameObject audiomenu;
    public GameObject controllersMenu;

    bool click = true;
    bool credits = false;
    bool trocou = false;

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
            trocou = true;
            SceneManager.LoadScene(5);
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
            SceneManager.LoadScene(1);
        }
    }


    // Update is called once per frame
    void Update()
    {
        if (click && Input.anyKeyDown)
        {
            click = false;
            mainMenu.SetActive(true);
            clickScene.SetActive(false);
        }

        if (credits && Input.anyKeyDown)
        {
            credits = false;
            creditsScene.SetActive(false);
        }
    }
    public void ShowSetUpMenu()
    {
        setUpMenu.SetActive(true);
    }
    public void ShowAudioMenu()
    {
        setUpMenu.SetActive(false);
        audiomenu.SetActive(true);
    }
    public void ShowControllersMenu()
    {
        setUpMenu.SetActive(false);
        controllersMenu.SetActive(true);
    }

    public void CloseSetUpMenu()
    {
        setUpMenu.SetActive(false);
    }
    public void CloseAudioMenu()
    {
        setUpMenu.SetActive(true);
        audiomenu.SetActive(false);
    }
    public void CloseControllersMenu()
    {
        setUpMenu.SetActive(true);
        controllersMenu.SetActive(false);
    }

    public void CloseGame()
    {
        //UnityEditor.EditorApplication.isPlaying = false;
        Application.Quit();
    }

    public void PlayGame()
    {
        FirstTime();
        if (!trocou)
        {
            GetDados();
        }
    }
    public void ShowCredits()
    {
        credits = true;
        creditsScene.SetActive(true);
    }
}
