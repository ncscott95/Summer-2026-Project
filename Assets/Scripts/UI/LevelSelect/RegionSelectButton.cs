using UnityEngine;

public class RegionSelectButton : OptionGroupButton
{
    [SerializeField] private LevelRegion _region;

    public void OnButtonClick()
    {
        LevelSelectUI.Instance.SelectRegion(_region);
    }
}
