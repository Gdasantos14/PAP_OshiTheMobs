using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "CharacterStats", menuName = "Talent")]
public class CharacterStats : ScriptableObject
{
    public string talent;
    public string health;
    public string damage;
    public string attackSpeed;
    public enum Type { Brawler, Melee, Ranged };
    public Type type;

    public enum Difficulty { Easy, Normal, Hard };
    public Difficulty difficulty;
    public GameObject character;

}
