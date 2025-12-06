using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[System.Serializable]
public class SubList
{
    public List<GameObject> items;
}
public class ItemSpawn : MonoBehaviour
{
    // Start is called before the first frame update
    public List<SubList> mainList;
    SubList selectedSublist;
    private GameObject spawnedItem;

    private void Start()
    {
        if (mainList.Count > 0)
        {
            // Choose a random sublist
            int randomIndex = Random.Range(0, 100);
            if (randomIndex >= 40)
            {
                selectedSublist = mainList[0];
            }
            else
            {
                if (randomIndex >= 15)
                {
                    selectedSublist = mainList[1];
                }
                else
                {
                    if (randomIndex >= 5)
                    {
                        selectedSublist = mainList[2];
                    }
                    else
                    {
                        selectedSublist = mainList[3];
                    }
                }
            }


            if (selectedSublist.items.Count > 0)
            {
                // Choose a random item from the selected sublist
                int randomItemIndex = Random.Range(0, selectedSublist.items.Count);
                GameObject selectedItemPrefab = selectedSublist.items[randomItemIndex];
                // Spawn the selected item
                spawnedItem = Instantiate(selectedItemPrefab, transform.position, transform.rotation);
                // Output the selected item
            }
            else
            {
                Debug.LogWarning("Selected sublist is empty.");
            }
        }
        else
        {
            Debug.LogWarning("Main list is empty.");
        }
    }

}
