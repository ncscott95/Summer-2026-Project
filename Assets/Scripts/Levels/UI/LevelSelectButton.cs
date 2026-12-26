using UnityEngine;
using TMPro;

public class LevelSelectButton : MonoBehaviour
{
    [Header("UI Elements")]
    [SerializeField] private TextMeshProUGUI _levelNameText;
    [SerializeField] private TextMeshProUGUI _levelScoreText;

    private LevelData _levelData;

    public void Initialize(LevelData levelData)
    {
        _levelData = levelData;

        if (_levelData == null)
        {
            Debug.LogError("Level data is null. Cannot initialize button.");
            return;
        }

        _levelNameText.text = _levelData.LevelName;
        _levelScoreText.text = "Highscore: " + GameManager.Instance.SaveData.GetHighscore(_levelData.LevelId);
    }

    public void OnButtonClick()
    {
        GameManager.Instance.StartGameplayLevel(_levelData);
    }
}
