
using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class PlayerSaveData
{
    public int goldCoins;
    public List<string> treasures = new List<string>();
}

public class SaveSystem : MonoBehaviour
{
    public void SaveGame(int gold, List<string> items)
    {
        PlayerSaveData data = new PlayerSaveData();

        data.goldCoins = gold;
        data.treasures = new List<string>(items);

        string json = JsonUtility.ToJson(data);

        PlayerPrefs.SetString("GoldenQuestSave", json);
        PlayerPrefs.Save();

        Debug.Log("Game Saved!");
    }

    public PlayerSaveData LoadGame()
    {
        if (!PlayerPrefs.HasKey("GoldenQuestSave"))
            return new PlayerSaveData();

        string json =
            PlayerPrefs.GetString("GoldenQuestSave");

        return JsonUtility.FromJson<PlayerSaveData>(json);
    }
}
