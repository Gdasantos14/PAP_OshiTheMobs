using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using UnityEngine.SceneManagement;
using TMPro;
using System.Globalization;
using System.IO.Pipes;
using System.Threading.Tasks;

public class ShopItemTxt : MonoBehaviour
{
    // Start is called before the first frame update
    ItemController itemController;
    GameObject targetObject;
    string price;
    Vector3 defaultpos;
    void Start()
    {
        itemController = gameObject.GetComponent<ItemController>();
        price = itemController.item.id.ToString();
        targetObject = GameObject.FindGameObjectWithTag("ShopTxt");
        defaultpos.x = targetObject.transform.position.x;
        defaultpos.y = targetObject.transform.position.y;
        defaultpos.z = targetObject.transform.position.z;
        GameObject canvasObject = GameObject.FindGameObjectWithTag("Canvas");
        GameObject duplicatedObject = Instantiate(targetObject, targetObject.transform.position, targetObject.transform.rotation, canvasObject.transform);
        duplicatedObject.tag = "ItemTxt";
        TMP_Text priceTxt;
        priceTxt = duplicatedObject.GetComponent<TMP_Text>();
        priceTxt.text = price;
        GameObject[] numberOfTxt = GameObject.FindGameObjectsWithTag("ItemTxt");
        if (numberOfTxt.Length == 1)
        {
            duplicatedObject.transform.position = defaultpos;
        }
        else
        {
            if (numberOfTxt.Length == 2)
            {
                defaultpos.x += 130;
                duplicatedObject.transform.position = defaultpos;
            }
            else
            {
                if (numberOfTxt.Length == 3)
                {
                    defaultpos.x += 260;
                    duplicatedObject.transform.position = defaultpos;
                }
                else
                {
                    defaultpos.x += 390;
                    duplicatedObject.transform.position = defaultpos;
                }
            }
        }
    }



}
