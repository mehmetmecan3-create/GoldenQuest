
using UnityEngine;

public class TreasureManager : MonoBehaviour
{
    public int totalGold = 0;

    public void CollectTreasure(int goldValue)
    {
        totalGold += goldValue;

        Debug.Log(
            "Treasure collected! Total gold: " + totalGold
        );
    }
}
