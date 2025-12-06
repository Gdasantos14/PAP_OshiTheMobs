using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class HealthUI : MonoBehaviour
{
    public GameObject maxHeartContainer;
    public GameObject heartContainer;
    public GameObject halfHeartContainer;
    public float fillMax;
    public float fillFull;
    public float fillHalf;
    public int currentHp;

    // Update is called once per frame
    void Update()
    {
        fillMax = (float)StatsController.GetMaxHP;
        fillMax = fillMax / StatsController.GetMaximumHp;
        maxHeartContainer.GetComponent<Image>().fillAmount = fillMax;
        currentHp = StatsController.GetHP;
        if (currentHp % 2 == 0)
        {
            fillFull = (float)StatsController.GetHP;
            fillFull = fillFull / StatsController.GetMaximumHp;
            heartContainer.GetComponent<Image>().fillAmount = fillFull;
            halfHeartContainer.SetActive(false);
        }
        else
        {
            halfHeartContainer.SetActive(true);
            fillHalf = (float)StatsController.GetHP + 1;
            fillHalf = fillHalf / StatsController.GetMaximumHp;
            halfHeartContainer.GetComponent<Image>().fillAmount = fillHalf;
            fillFull = (float)StatsController.GetHP - 1;
            fillFull = fillFull / StatsController.GetMaximumHp;
            heartContainer.GetComponent<Image>().fillAmount = fillFull;
        }

    }
}
