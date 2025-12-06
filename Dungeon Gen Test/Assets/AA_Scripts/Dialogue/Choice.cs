using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Globalization;
using System.IO.Pipes;

public class Choice : MonoBehaviour
{

    public DialogueMono conversationMono;

    bool isTalking = false;

    float distance;

    public GameObject player;
    public AudioSource[] sounds;
    public GameObject dialogueUI;
    public GameObject InputField;
    public GameObject SubmitBtn;
    public Image characterSprite;

    public int maxMessages;
    public int currentMessage;
    public int maxResponses;
    public int currentResponse;

    public TMP_Text npcName;
    public TMP_Text npcDialogueBox;
    // Start is called before the first frame update
    void Start()
    {
        dialogueUI.SetActive(false);
        sounds = player.GetComponents<AudioSource>();
        StartConversation();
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
                InputField.SetActive(true);
                SubmitBtn.SetActive(true);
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
}
