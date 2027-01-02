using UnityEngine;
using System.Collections.Generic;

public class ScoringSystem : Singleton<ScoringSystem>
{
    struct ScoreEntry
    {
        public string EntryName;
        public float ScoreValue;

        public ScoreEntry(string entryName, float scoreValue)
        {
            EntryName = entryName;
            ScoreValue = scoreValue;
        }
    }

    private const float MultiplierDecayRate = 0.5f; // Decay rate per spin
    private const float MultiplierGainRate = 0.5f; // Gain rate per successful binding
    private const float MaxMultiplier = 3f; // Maximum multiplier value

    public int CurrentScore { get; private set; } = 0;
    public float CurrentMultiplier { get; private set; } = 1f;

    [SerializeField] private ScoreUI _scoreUI;
    private List<ScoreEntry> _scoreQueue = new List<ScoreEntry>();

    public override void Awake()
    {
        base.Awake();

        _scoreUI.Initialize(this);
    }

    void Start()
    {
        _scoreUI.UpdateUI();
    }

    public void AddEntry(string entryName, float scoreValue, bool incrementMultiplier)
    {
        _scoreQueue.Add(new ScoreEntry(entryName, scoreValue));
        if (incrementMultiplier) CurrentMultiplier = Mathf.Min(MaxMultiplier, CurrentMultiplier + MultiplierGainRate);

        _scoreUI.AddQueueEntry(entryName, scoreValue);
        _scoreUI.UpdateUI();
    }

    public void DoMultiplierDecay()
    {
        CurrentMultiplier = Mathf.Max(1f, CurrentMultiplier - MultiplierDecayRate);
        _scoreUI.UpdateUI();
    }

    public void ResetMultiplier()
    {
        CurrentMultiplier = 1f;
        _scoreUI.UpdateUI();
    }

    public void ClearQueue()
    {
        _scoreQueue.Clear();
        _scoreUI.ClearQueue();
        _scoreUI.UpdateUI();
    }

    public void ScoreTargetHit(LevelTargetItem targetItem)
    {
        float totalScore = targetItem.PointValue;
        foreach (ScoreEntry score in _scoreQueue)
        {
            totalScore += score.ScoreValue;
        }

        CurrentScore += Mathf.RoundToInt(totalScore * CurrentMultiplier);

        _scoreQueue.Clear();
        _scoreUI.ClearQueue();
        _scoreUI.UpdateUI();
    }
}
