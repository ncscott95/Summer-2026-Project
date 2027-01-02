using System.Collections.Generic;

public class SaveData
{
    public Dictionary<string, int> Highscores = new();

    public void SaveCurrentHighscore(int score)
    {
        SaveHighscore(GameManager.Instance.CurrentLevelData.LevelId, score);
    }

    public void SaveHighscore(string levelID, int score)
    {
        Highscores[levelID] = score;
    }

    public int GetHighscore(string levelID)
    {
        if (Highscores.TryGetValue(levelID, out int score))
        {
            return score;
        }
        else
        {
            Highscores[levelID] = 0;
            return 0;
        }
    }
}
