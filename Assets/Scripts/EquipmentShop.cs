using UnityEngine;

public class EquipmentShop : MonoBehaviour
{
    public int goldCoins = 0;

    public int detectorLevel = 1;
    public int shovelLevel = 1;
    public int backpackLevel = 1;

    public void BuyDetectorUpgrade()
    {
        if (goldCoins >= 100)
        {
            goldCoins -= 100;
            detectorLevel++;
            Debug.Log("Detector upgraded!");
        }
    }

    public void BuyShovelUpgrade()
    {
        if (goldCoins >= 75)
        {
            goldCoins -= 75;
            shovelLevel++;
            Debug.Log("Shovel upgraded!");
        }
    }

    public void BuyBackpackUpgrade()
    {
        if (goldCoins >= 50)
        {
            goldCoins -= 50;
            backpackLevel++;
            Debug.Log("Backpack upgraded!");
        }
    }
}
