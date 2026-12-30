
using UnityEngine;

public class EquipmentShop : MonoBehaviour
{
    public int goldCoins = 0;

    public int detectorLevel = 1;
    public int shovelLevel = 1;
    public int backpackLevel = 1;

    public bool BuyDetectorUpgrade()
    {
        int price = detectorLevel * 100;

        if (goldCoins < price)
            return false;

        goldCoins -= price;
        detectorLevel++;

        Debug.Log("Detector upgraded!");
        return true;
    }

    public bool BuyShovelUpgrade()
    {
        int price = shovelLevel * 75;

        if (goldCoins < price)
            return false;

        goldCoins -= price;
        shovelLevel++;

        Debug.Log("Shovel upgraded!");
        return true;
    }

    public bool BuyBackpackUpgrade()
    {
        int price = backpackLevel * 150;

        if (goldCoins < price)
            return false;

        goldCoins -= price;
        backpackLevel++;

        Debug.Log("Backpack upgraded!");
        return true;
    }
}
