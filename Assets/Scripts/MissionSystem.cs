using UnityEngine;

public class MissionSystem : MonoBehaviour
{
    public int treasuresToFind = 5;
    public int treasuresFound = 0;

    public void TreasureFound()
    {
        treasuresFound++;

        Debug.Log("Treasures found: "
            + treasuresFound + "/" + treasuresToFind);

        if (treasuresFound >= treasuresToFind)
        {
            Debug.Log("MISSION COMPLETED!");
        }
    }
}
