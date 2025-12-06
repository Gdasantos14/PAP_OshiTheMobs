using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DropsPool : MonoBehaviour
{
    public GameObject droppeditemPrefab;
    public List<Loot> lootList = new List<Loot>();

    Loot GetDrop()
    {

        int randomNum = Random.Range(1, 101);
        List<Loot> possibleItems = new List<Loot>();
        foreach (Loot item in lootList)
        {
            if (randomNum <= item.dropChance)
            {
                possibleItems.Add(item);
            }
        }
        if (possibleItems.Count > 0)
        {
            int lowestProb = 101;
            Loot itemWithLowestProb = null;
            foreach (Loot item in possibleItems)
            {
                if (item.dropChance < lowestProb)
                {
                    lowestProb = item.dropChance;
                    itemWithLowestProb = item;
                }
            }
            return itemWithLowestProb;
        }
        else
        {
            Debug.Log("No loot dropped");
            return null;
        }

    }


    public void InstantiateLoot(Vector3 spawnPosition)
    {
        Loot droppedItem = GetDrop();
        if (droppedItem != null)
        {
            GameObject lootGameObject = Instantiate(droppeditemPrefab, spawnPosition, Quaternion.identity);
            lootGameObject.GetComponent<SpriteRenderer>().sprite = droppedItem.lootSprite;
            lootGameObject.tag = droppedItem.lootName;
            float dropForce = 32f;
            Vector3 dropDirection = new Vector3(Random.Range(-1f, 1f), Random.Range(-1f, 1f), 0);
            lootGameObject.GetComponent<Rigidbody>().AddForce(dropDirection * dropForce, ForceMode.Impulse);
            Debug.Log("Objeto criado");
        }
    }
}
