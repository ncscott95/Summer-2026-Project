using TMPro;
using UnityEngine;

public class LevelCompleteUI : MonoBehaviour
{
    [SerializeField] private GameObject _levelCompleteScreen;
    [SerializeField] private TextMeshProUGUI _levelCompleteScore;

    public void Show(int score)
    {
        _levelCompleteScore.text = score.ToString();
        _levelCompleteScreen.SetActive(true);
    }

    public void Hide()
    {
        _levelCompleteScreen.SetActive(false);
    }
}
