using UnityEngine;

public class RegionSelectButton : OptionGroupButton
{
    [SerializeField] private LevelRegion _region;

    public void OnButtonClick()
    {
        LevelSelectManager.Instance.SelectRegion(_region);
    }
}
