using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class LobbyInteract : MonoBehaviour
{
    public bool on = false;
    public bool showing = false;
    GameObject player;
    public GameObject interactTxt;
    public GameObject other1;
    public GameObject other2;
    public GameObject other3;
    public GameObject predio;
    public GameObject screen;

    // Start is called before the first frame update
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
    }

    public void ExitScreen()
    {
        Time.timeScale = 1;
        predio.SetActive(true);
        other1.SetActive(true);
        other2.SetActive(true);
        other3.SetActive(true);
        showing = false;
    }
    public void StartGame()
    {
        SceneManager.LoadScene(3);
    }
    public void StartTutorial()
    {
        SceneManager.LoadScene(2);
    }
    public void StartPerdido()
    {
        SceneManager.LoadScene(6);
    }
    // Update is called once per frame
    void Update()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        if (Time.timeScale == 1)
        {
            showing = false;
        }
        if (showing)
        {
            Time.timeScale = 0;
        }
        else
        {
            screen.SetActive(false);
            Time.timeScale = 1;
        }
        if ((Mathf.Abs(player.transform.position.x - transform.position.x) < 60 && Mathf.Abs(player.transform.position.y - transform.position.y) < 60) && !showing)
        {
            on = true;
        }
        else
        {
            on = false;
        }
        if (on)
        {
            interactTxt.SetActive(true);
        }
        else
        {
            interactTxt.SetActive(false);
        }
        if (on && Input.GetKeyDown(KeyCode.F))
        {
            predio.SetActive(false);
            other1.SetActive(false);
            other2.SetActive(false);
            other3.SetActive(false);
            screen.SetActive(true);
            Time.timeScale = 0;
            showing = true;
        }

    }
}
