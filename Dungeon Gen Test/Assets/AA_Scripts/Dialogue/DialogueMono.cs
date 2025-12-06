using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[CreateAssetMenu(fileName = "New Dialogue", menuName = "Dialogue/New Dialogue")]
public class DialogueMono : Dialogue { }

[System.Serializable]
public class Dialogue : ScriptableObject
{
    public string npcName;
    public charLine[] messages;
}

[System.Serializable]
public class charLine
{
    public Sprite charSprite;
    public AudioClip audio;
    [TextArea(3, 15)]
    public string messageText;
    public Response[] responses;
}

[System.Serializable]
public class Response
{
    [TextArea(3, 15)]
    public string responseText;
}