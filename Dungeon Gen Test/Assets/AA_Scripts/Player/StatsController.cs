using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StatsController : MonoBehaviour
{

    public static StatsController instance;
    private static int keys = 0;
    private static int coins = 0;
    private static int diamonds = 0;
    private static int bombs = 2;
    private static int hP = 5;
    private static int currentMaxHP = 10;
    private static int maximumHP = 12;
    private static int currentBlueHP;
    private static int currentBlackHP;
    public static float moveSpeed = 80000f;
    private static float bulletLifetime = 1.5f;
    private static float fireRate = 0.8f;
    private static float bulletSize = 7f;
    private static float damage = 3.5f;
    private static float shotSpeed = 200f;
    private static int luck = 0;
    private static int kanataChance = 0;
    private static int towaChance = 0;
    // public Text HpText;

    //Gets and Sets to manipulate stas when recieving/picking up an item


    public static int GetMaximumHp
    {
        get { return maximumHP; }
        set { maximumHP = value; }
    }
    public static int GetBombs
    {
        get { return bombs; }
        set { bombs = value; }
    }
    public static int GetKeys
    {
        get { return keys; }
        set { keys = value; }
    }
    public static int GetCoins
    {
        get { return coins; }
        set { coins = value; }
    }
    public static int GetDiamonds
    {
        get { return diamonds; }
        set { diamonds = value; }
    }
    public static int GetHP
    {
        get { return hP; }
        set { hP = value; }
    }
    public static float GetLifetime
    {
        get { return bulletLifetime; }
        set { bulletLifetime = value; }
    }
    public static int GetMaxHP
    {
        get { return currentMaxHP; }
        set { currentMaxHP = value; }
    }
    public static int GetBlueHP
    {
        get { return currentBlueHP; }
        set { currentBlueHP = value; }
    }
    public static int GetBlackHP
    {
        get { return currentBlackHP; }
        set { currentBlackHP = value; }
    }
    public static float GetSpeed
    {
        get { return moveSpeed; }
        set { moveSpeed = value; }
    }
    public static float GetDamage
    {
        get { return damage; }
        set { damage = value; }
    }
    public static float GetShotSpeed
    {
        get { return shotSpeed; }
        set { shotSpeed = value; }
    }
    public static float GetBulletSize
    {
        get { return bulletSize; }
        set { bulletSize = value; }
    }
    public static int GetLuck
    {
        get { return luck; }
        set { luck = value; }
    }
    public static int GetKanata
    {
        get { return kanataChance; }
        set { kanataChance = value; }
    }
    public static int GetTowa
    {
        get { return towaChance; }
        set { towaChance = value; }
    }
    public static float GetFireRate
    {
        get { return fireRate; }
        set { fireRate = value; }
    }


    //Damaging and killing player health
    public static void DamagePlayer(int damage)
    {
        hP -= damage;
        Debug.Log("Vida atual = " + StatsController.GetHP);
        if (hP <= 0)
        {
            Debug.Log("IS DED");
        }
    }

    void Awake()
    {
        //Singleton
        if (instance == null)
        {
            instance = this;
        }
    }
}