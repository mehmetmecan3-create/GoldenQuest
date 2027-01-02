using UnityEngine;
using System.Collections.Generic;

public class InventorySystem : MonoBehaviour
{
    public int goldCoins = 0;

    public List<string> collectedTreasures =
        new List<string>();

    public void AddTreasure(string treasureName, int goldValue)
    {
        collectedTreasures.Add(treasureName);
        goldCoins += goldValue;

        Debug.Log("Collected: " + treasureName);
        Debug.Log("Gold Coins: " + goldCoins);
    }
}
