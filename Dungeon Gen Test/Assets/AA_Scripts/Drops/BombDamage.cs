using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BombDamage : MonoBehaviour
{
    private void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.tag == "Player")
        {
            StatsController.DamagePlayer(1);
        }
        if (other.gameObject.tag == "Enemy")
        {
            Debug.Log("Inimigo Detetado");
        }
        if (other.gameObject.tag == "Object")
        {
            Debug.Log("Objeto Detetado");
            Destroy(other.gameObject);
        }
    }
}
