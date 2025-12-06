using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Restart : MonoBehaviour
{

    private float timer = 0f;
    public float holdDuration = 2.5f;
    void Update()
    {
        if (Input.GetKey(KeyCode.R))
        {//reload scene
            timer += Time.deltaTime;
            if (timer >= holdDuration)
            {
                // Do something after the key has been held for 2.5 seconds
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            }
        }
        else
        {
            timer = 0f;
        }
    }
}
