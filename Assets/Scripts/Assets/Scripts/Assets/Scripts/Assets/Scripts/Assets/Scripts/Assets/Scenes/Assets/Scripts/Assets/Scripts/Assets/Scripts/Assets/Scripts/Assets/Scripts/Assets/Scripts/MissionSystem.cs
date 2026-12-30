
using UnityEngine;

public class MissionSystem : MonoBehaviour
{
    public int coinsFound;
    public int missionTarget = 3;

    public bool missionCompleted;

    public void FoundCoin()
    {
        if (missionCompleted)
            return;

        coinsFound++;

        Debug.Log("Coins found: " + coinsFound);

        if (coinsFound >= missionTarget)
        {
            missionCompleted = true;
            Debug.Log("MISSION COMPLETED!");
        }
    }

    public void ResetMission()
    {
        coinsFound = 0;
        missionCompleted = false;
    }
}
