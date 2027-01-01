using TMPro;
using UnityEngine;

public class LevelManager : Singleton<LevelManager>
{
    [SerializeField] private TargetSpawner _targetSpawner;
    [SerializeField] private GameObject _levelCompleteScreen;
    [SerializeField] private TextMeshProUGUI _levelCompleteScore;

    public void LoadLevel(LevelData levelData)
    {
        _levelCompleteScreen.SetActive(false);
        _targetSpawner.Initialize(levelData);
        RopeDartSystem.Instance.InitializeSystem();
        StartLevel();
    }

    public void StartLevel()
    {
        RopeDartSystem.Instance.StartSystem();
        _targetSpawner.SpawnNextTarget();
    }

    public void OnTargetHit(LevelTargetItem targetItem)
    {
        Debug.Log($"Target of type {targetItem.TargetType} hit at position {targetItem.SpawnPosition}");
        ScoringSystem.Instance.ScoreHit(targetItem);
        _targetSpawner.OnTargetDestroy(targetItem);
    }

    public void OnTargetExpire(LevelTargetItem targetItem)
    {
        Debug.Log($"Target of type {targetItem.TargetType} expired at position {targetItem.SpawnPosition}");
        _targetSpawner.OnTargetDestroy(targetItem);
    }

    public void CompleteLevel()
    {
        int score = ScoringSystem.Instance.CurrentScore;
        GameManager.Instance.SaveData.SaveCurrentHighscore(score);
        _levelCompleteScore.text = score.ToString();
        _levelCompleteScreen.SetActive(true);
        RopeDartSystem.Instance.StopSystem();
    }
}
