
using UnityEngine;
using System.Collections.Generic;

public class InventorySystem : MonoBehaviour
{
    public int goldCoins = 0;

    public List<string> collectedTreasures =
        new List<string>();

    public void AddTreasure(string treasureName, int value)
    {
        collectedTreasures.Add(treasureName);
        goldCoins += value;

        Debug.Log("Found: " + treasureName);
        Debug.Log("Gold: " + goldCoins);
    }
}
