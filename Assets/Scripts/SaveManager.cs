using UnityEngine;
using System.IO;

[System.Serializable]
public class SaveData
{
    public int HighScore;
    public int TotalCoins;
}

public class SaveManager : MonoBehaviour
{
    public static SaveManager Instance { get; private set; }
    
    public SaveData CurrentData { get; private set; }
    private string saveFilePath;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        
        saveFilePath = Application.persistentDataPath + "/savedata.json";
        LoadData();
    }

    public void LoadData()
    {
        if (File.Exists(saveFilePath))
        {
            try
            {
                string json = File.ReadAllText(saveFilePath);
                CurrentData = JsonUtility.FromJson<SaveData>(json);
            }
            catch (System.Exception e)
            {
                Debug.LogError("Failed to load save data: " + e.Message);
                CurrentData = new SaveData();
            }
        }
        else
        {
            CurrentData = new SaveData();
        }
    }

    public void SaveData()
    {
        try
        {
            string json = JsonUtility.ToJson(CurrentData, true);
            File.WriteAllText(saveFilePath, json);
        }
        catch (System.Exception e)
        {
            Debug.LogError("Failed to save game data: " + e.Message);
        }
    }

    public void AddCoins(int amount)
    {
        CurrentData.TotalCoins += amount;
        SaveData();
    }

    public void UpdateHighScore(int score)
    {
        if (score > CurrentData.HighScore)
        {
            CurrentData.HighScore = score;
            SaveData();
        }
    }
}
