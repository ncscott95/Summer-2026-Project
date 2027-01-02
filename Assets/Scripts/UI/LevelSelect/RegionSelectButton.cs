using UnityEngine;

public class RegionSelectButton : OptionGroupButton
{
    [SerializeField] private LevelRegion _region;
    private LevelSelectUI _levelSelectUI;

    public void Initialize(LevelSelectUI levelSelectUI)
    {
        _levelSelectUI = levelSelectUI;
    }

    public void OnButtonClick()
    {
        _levelSelectUI.SelectRegion(_region);
    }
}
