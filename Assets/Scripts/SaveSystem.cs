using UnityEngine;

[System.Serializable]
public class PlayerSaveData
{
    public int goldCoins;
    public int treasuresFound;
}

public class SaveSystem : MonoBehaviour
{
    public void Save(int gold, int treasures)
    {
        PlayerSaveData data = new PlayerSaveData();

        data.goldCoins = gold;
        data.treasuresFound = treasures;

        string json = JsonUtility.ToJson(data);

        PlayerPrefs.SetString("PlayerSave", json);
        PlayerPrefs.Save();

        Debug.Log("Game Saved!");
    }

    public PlayerSaveData Load()
    {
        if (!PlayerPrefs.HasKey("PlayerSave"))
            return new PlayerSaveData();

        string json = PlayerPrefs.GetString("PlayerSave");

        return JsonUtility.FromJson<PlayerSaveData>(json);
    }
}
