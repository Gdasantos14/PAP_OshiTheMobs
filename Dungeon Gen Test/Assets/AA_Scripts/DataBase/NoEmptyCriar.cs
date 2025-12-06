using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
public class NoEmptyCriar : MonoBehaviour
{
    [SerializeField]
    private InputField username;
    public Button BtnLogin;
    public void Update()
    {
        if (username.GetComponent<InputField>().text != "")
        {
            BtnLogin.enabled = true;
        }
        else
        {
            BtnLogin.enabled = false;
        }
    }
}
