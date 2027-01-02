using UnityEngine;
using TMPro;

public class ScoreUI : MonoBehaviour
{
    private ScoringSystem _scoringSystem;
    public void Initialize(ScoringSystem scoringSystem) => _scoringSystem = scoringSystem;

    [SerializeField] private TextMeshProUGUI _scoreText;
    [SerializeField] private TextMeshProUGUI _multiplierText;
    [SerializeField] private GameObject _queueContainer;
    [SerializeField] private GameObject _queueEntryPrefab;

    public void AddQueueEntry(string entryName, float scoreValue)
    {
        GameObject queueEntry = Instantiate(_queueEntryPrefab, _queueContainer.transform);
        TextMeshProUGUI queueEntryText = queueEntry.GetComponentInChildren<TextMeshProUGUI>();
        if (queueEntryText != null) queueEntryText.text = $"{entryName}: +{scoreValue}";
    }

    public void ClearQueue()
    {
        foreach (Transform child in _queueContainer.transform)
        {
            Destroy(child.gameObject);
        }
    }

    public void UpdateUI()
    {
        if (_scoreText != null) _scoreText.text = _scoringSystem.CurrentScore.ToString();
        if (_multiplierText != null) _multiplierText.text = $"x{_scoringSystem.CurrentMultiplier:F1}";
    }
}
