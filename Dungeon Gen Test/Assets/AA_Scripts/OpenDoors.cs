using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OpenDoors : MonoBehaviour
{
    public Sprite spriteClose;
    public Sprite spriteOpen;
    private SpriteRenderer spriteRenderer;
    BoxCollider box;

    private void Start()
    {
        box = GetComponent<BoxCollider>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }
    private void Update()
    {
        if (box.isTrigger == true)
        {
            spriteRenderer.sprite = spriteOpen;
        }
        else
        {
            spriteRenderer.sprite = spriteClose;
        }
    }

}
