using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class LevelSelectUI : MonoBehaviour
{
    [SerializeField] private List<RegionSelectButton> _regionButtons;
    [SerializeField] private TextMeshProUGUI _regionTitleText;
    [SerializeField] private Transform _levelButtonContainer;
    [SerializeField] private GameObject _levelButtonPrefab;

    private LevelRegion _currentRegion = LevelRegion.Demo;

    void Start()
    {
        foreach (RegionSelectButton button in _regionButtons)
        {
            button.Initialize(this);
        }

        // TODO: eventually, Demo will be used as an empty state and does not show any levels
        _currentRegion = LevelRegion.Demo;

        UpdateLevelButtons();
    }

    public void SelectRegion(LevelRegion region)
    {
        _currentRegion = region;
        UpdateLevelButtons();
    }

    private void UpdateLevelButtons()
    {
        LevelList levelList = LevelDatabase.Instance.GetLevelListByRegion(_currentRegion);
        
        foreach (Transform child in _levelButtonContainer)
        {
            Destroy(child.gameObject);
        }

        for (int i = 0; i < levelList.Levels.Count; i++)
        {
            GameObject newButton = Instantiate(_levelButtonPrefab, _levelButtonContainer);
            newButton.GetComponent<LevelSelectButton>().Initialize(levelList.Levels[i]);
        }

        _regionTitleText.text = $"{_currentRegion} Levels";
    }
}
