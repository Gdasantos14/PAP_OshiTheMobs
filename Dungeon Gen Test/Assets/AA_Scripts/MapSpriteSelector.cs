using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MapSpriteSelector : MonoBehaviour
{

    public Sprite spU, spD, spR, spL, spUD, spRL, spUR, spUL, spDR, spDL, spULD, spRUL, spDRU, spLDR, spUDRL;
    public bool up, down, left, right;
    public int type; // 0: normal, 1: enter , 2: secret, 3: shop, 4: treasure, 5: boss
    public Color normalColor, startColor, secretColor, shopColor, treasureColor, bossColor;
    Color mainColor;
    public bool visited = false;
    SpriteRenderer rend;
    public void Taiko()
    {
        rend = GetComponent<SpriteRenderer>();
        mainColor = normalColor;
        PickSprite();
        PickColor();
    }
    void PickSprite()
    { //picks correct sprite based on the four door bools
        if (up)
        {
            if (down)
            {
                if (right)
                {
                    if (left)
                    {
                        rend.sprite = spUDRL;
                    }
                    else
                    {
                        rend.sprite = spDRU;
                    }
                }
                else if (left)
                {
                    rend.sprite = spULD;
                }
                else
                {
                    rend.sprite = spUD;
                }
            }
            else
            {
                if (right)
                {
                    if (left)
                    {
                        rend.sprite = spRUL;
                    }
                    else
                    {
                        rend.sprite = spUR;
                    }
                }
                else if (left)
                {
                    rend.sprite = spUL;
                }
                else
                {
                    rend.sprite = spU;
                }
            }
            return;
        }
        if (down)
        {
            if (right)
            {
                if (left)
                {
                    rend.sprite = spLDR;
                }
                else
                {
                    rend.sprite = spDR;
                }
            }
            else if (left)
            {
                rend.sprite = spDL;
            }
            else
            {
                rend.sprite = spD;
            }
            return;
        }
        if (right)
        {
            if (left)
            {
                rend.sprite = spRL;
            }
            else
            {
                rend.sprite = spR;
            }
        }
        else
        {
            rend.sprite = spL;
        }
    }

    void PickColor()
    {
        if (type == 0)
        {
            mainColor = normalColor;
        }
        if (type == 1)
        {
            mainColor = startColor;
            visited = true;
        }
        else if (type == 2)
        {
            mainColor = secretColor;
        }
        else if (type == 3)
        {
            mainColor = shopColor;
        }
        else if (type == 4)
        {
            mainColor = treasureColor;
        }
        else if (type == 5)
        {
            mainColor = bossColor;
        }
        rend.color = mainColor;
    }
}