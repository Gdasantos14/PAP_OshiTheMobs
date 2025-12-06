using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Globalization;
using System.IO.Pipes;
using Mono.Data.Sqlite;
using System.Data;
using UnityEngine.SceneManagement;

public class FinalScene : MonoBehaviour
{
    public DialogueMono conversationMono;

    bool isTalking = false;

    float distance;

    public GameObject player;
    public AudioSource[] sounds;
    public GameObject dialogueUI;
    public GameObject BotanImg;
    public GameObject BotanBtn;
    public GameObject AmeImg;
    public GameObject Amebtn;
    public Image characterSprite;

    public GameObject InputField;
    public GameObject SubmitBtn;

    public GameObject UI;
    public GameObject noChoice;
    public GameObject yesChoice;

    public int maxMessages;
    public int currentMessage;
    public int maxResponses;
    public int currentResponse;

    public TMP_Text npcName;
    public TMP_Text npcDialogueBox;


    private string bd = "URI=file:./data.db";
    IDbConnection ligacaoBD;


    public void Ligacao()
    {
        ligacaoBD = new SqliteConnection(bd);
        ligacaoBD.Open();
    }

    // Start is called before the first frame update
    void Start()
    {
        DbForScene db = UI.GetComponent<DbForScene>();
        string usernameTemp = db.GetUsername();
        player.name = usernameTemp;
        // SubmitBtn.SetActive(false);
        // InputField.SetActive(false);
        // dialogueUI.SetActive(false);
        sounds = player.GetComponents<AudioSource>();
        noChoice.SetActive(false);
        yesChoice.SetActive(false);
        StartConversation();
        SubmitBtn.SetActive(false);
        InputField.SetActive(false);
    }

    void LateUpdate()
    {
        if (isTalking && (Input.GetMouseButtonDown(0)))
        {
            nextMessage();
        }
    }


    void StartConversation()
    {
        // define the max and the current
        maxMessages = conversationMono.messages.Length;
        currentMessage = 0;
        maxResponses = conversationMono.messages[currentMessage].responses.Length;
        currentResponse = 0;
        // set talking state
        isTalking = true;
        //play audio
        if (conversationMono.messages[currentMessage].audio != null)
        {
            PlayCharAudio();
        }
        //set the ui
        dialogueUI.SetActive(true);
        npcName.text = conversationMono.npcName;
        npcDialogueBox.text = conversationMono.messages[0].messageText;
        characterSprite.sprite = conversationMono.messages[0].charSprite;
    }

    void nextMessage()
    {

        if (currentResponse < maxResponses)
        {
            npcName.text = player.name;
            npcDialogueBox.text = conversationMono.messages[currentMessage].responses[currentResponse].responseText;
            currentResponse += 1;
            //sounds[1].Play();
        }
        else if (currentResponse == maxResponses)
        {
            if ((currentMessage + 1) == maxMessages)
            {
                Amebtn.SetActive(true);
                AmeImg.SetActive(true);
                BotanBtn.SetActive(true);
                BotanImg.SetActive(true);
                EndDialogue();
            }
            else if ((currentMessage + 1) < maxMessages)
            {
                currentMessage += 1;
                npcName.text = conversationMono.npcName;
                if (conversationMono.messages[currentMessage].audio != null)
                {
                    PlayCharAudio();
                }
                //sounds[1].Play();
                npcDialogueBox.text = conversationMono.messages[currentMessage].messageText;
                characterSprite.sprite = conversationMono.messages[currentMessage].charSprite;
                currentResponse = 0;
                maxResponses = conversationMono.messages[currentMessage].responses.Length;
            }
        }
    }

    void PlayCharAudio()
    {
        GetComponent<AudioSource>().clip = conversationMono.messages[currentMessage].audio;
        GetComponent<AudioSource>().Play();
    }

    void EndDialogue()
    {
        //hide the character
        //gameObject.active = true;
        // set talking state
        isTalking = false;
        // pause the game and unlock the cursor
        Time.timeScale = 1f;
        //set the ui
        dialogueUI.SetActive(false);
        //GetComponent<Animator>().SetTrigger("FinishedTalking");
    }

    public void UnlockBotan()
    {
        Ligacao();
        IDbCommand cmnd = ligacaoBD.CreateCommand();
        cmnd.CommandText = "UPDATE Characters SET state = 1 WHERE charId = 1";
        IDataReader reader = cmnd.ExecuteReader();
        IDbCommand cmnd2 = ligacaoBD.CreateCommand();
        cmnd2.CommandText = "UPDATE Characters SET active = 1 WHERE charId = 1";
        IDataReader reader2 = cmnd2.ExecuteReader();
        SceneManager.LoadScene(2);
    }
    public void UnlockAme()
    {
        Ligacao();
        IDbCommand cmnd = ligacaoBD.CreateCommand();
        cmnd.CommandText = "UPDATE Characters SET state = 1 WHERE charId = 2";
        IDataReader reader = cmnd.ExecuteReader();
        IDbCommand cmnd2 = ligacaoBD.CreateCommand();
        cmnd2.CommandText = "UPDATE Characters SET active = 1 WHERE charId = 2";
        IDataReader reader2 = cmnd2.ExecuteReader();
        SceneManager.LoadScene(2);
    }

}
