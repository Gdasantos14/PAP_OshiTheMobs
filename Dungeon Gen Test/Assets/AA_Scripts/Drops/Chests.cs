using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Chests : MonoBehaviour
{
    Rigidbody rb;
    BoxCollider bc;
    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        bc = GetComponent<BoxCollider>();
    }
    bool opened = false;
    private void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.tag == "Player" && !opened)
        {
            opened = true;
            GetComponent<DropsPool>().InstantiateLoot(transform.position);
            Destroy(rb);
            Destroy(bc);
            Destroy(gameObject);
        }
    }
}
