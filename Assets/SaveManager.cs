using UnityEngine;
using System.IO;


public class SaveManager : MonoBehaviour
{
    string savePath;

    void Start()
    {
        savePath = UnityEngine.Application.persistentDataPath + "/savegame.json";
    }

    public void SaveGame()
    {
        GameSaveData data = new GameSaveData();

        data.playerName = GameData.PlayerName;
        data.score = GameManager.instance.score;
        data.level = GameManager.instance.level;
        data.timePlayed = GameManager.instance.timePlayed;

        string json = JsonUtility.ToJson(data, true);

        File.WriteAllText(savePath, json);

        Debug.Log("SAVE:\n" + json);
    }

    public void LoadGame()
    {
        if (File.Exists(savePath))
        {
            string json = File.ReadAllText(savePath);

            GameSaveData data = JsonUtility.FromJson<GameSaveData>(json);

            GameData.PlayerName = data.playerName;
            GameManager.instance.score = data.score;
            GameManager.instance.level = data.level;
            GameManager.instance.timePlayed = data.timePlayed;

            Debug.Log("LOAD:\n" + json);
        }
    }
}