using UnityEngine;

public class LevelManager : Singleton<LevelManager>
{
    [SerializeField] private TargetSpawner _targetSpawner;
    [SerializeField] private LevelCompleteUI _levelCompleteUI;

    private RopeDartSystem _ropeDartSystem;
    private ScoringSystem _scoringSystem;

    public void LoadLevel(LevelData levelData)
    {
        _ropeDartSystem = RopeDartSystem.Instance;
        _scoringSystem = ScoringSystem.Instance;

        _levelCompleteUI.Hide();
        _ropeDartSystem.InitializeSystem();
        _targetSpawner.Initialize(this, levelData);

        StartLevel();
    }

    public void StartLevel()
    {
        _ropeDartSystem.StartSystem();
        _targetSpawner.SpawnNextTarget();
    }

    public void OnTargetHit(LevelTargetItem targetItem)
    {
        if (!_ropeDartSystem.CanHitTarget()) return;

        _ropeDartSystem.OnTargetHit(targetItem);
        _scoringSystem.ScoreTargetHit(targetItem);

        _targetSpawner.OnTargetDestroy(targetItem);
    }

    public void OnTargetExpire(LevelTargetItem targetItem)
    {
        _scoringSystem.ResetMultiplier();

        _targetSpawner.OnTargetDestroy(targetItem);
    }

    public void CompleteLevel()
    {
        int score = _scoringSystem.CurrentScore;
        GameManager.Instance.SaveData.SaveCurrentHighscore(score);
        _levelCompleteUI.Show(score);
        _ropeDartSystem.StopSystem();
    }
}
