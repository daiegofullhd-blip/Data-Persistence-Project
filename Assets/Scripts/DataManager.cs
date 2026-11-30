using System;
using System.IO;
using UnityEngine;

[DefaultExecutionOrder(-1000)]
public class DataManager : MonoBehaviour
{
    public static DataManager Instance { get; private set; }

    public string PlayerName { get; set; } = "Player";
    public string BestPlayerName { get; private set; } = "Nobody";
    public int BestScore { get; private set; }

    private string SavePath => Path.Combine(Application.persistentDataPath, "highscore.json");

    [Serializable]
    private class HighScoreData
    {
        public string playerName;
        public int score;
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        LoadHighScore();
    }

    public bool TryUpdateHighScore(int score)
    {
        if (score <= BestScore)
        {
            return false;
        }

        BestScore = score;
        BestPlayerName = string.IsNullOrWhiteSpace(PlayerName) ? "Player" : PlayerName.Trim();
        SaveHighScore();
        return true;
    }

    public void SaveHighScore()
    {
        try
        {
            var data = new HighScoreData
            {
                playerName = BestPlayerName,
                score = BestScore
            };
            File.WriteAllText(SavePath, JsonUtility.ToJson(data, true));
        }
        catch (Exception exception)
        {
            Debug.LogWarning($"Could not save the high score: {exception.Message}");
        }
    }

    private void LoadHighScore()
    {
        if (!File.Exists(SavePath))
        {
            return;
        }

        try
        {
            var data = JsonUtility.FromJson<HighScoreData>(File.ReadAllText(SavePath));
            if (data == null || data.score < 0 || string.IsNullOrWhiteSpace(data.playerName))
            {
                return;
            }

            BestPlayerName = data.playerName.Trim();
            BestScore = data.score;
        }
        catch (Exception exception)
        {
            Debug.LogWarning($"Could not load the high score: {exception.Message}");
        }
    }
}
