using UnityEngine;
using UnityEngine.EventSystems;

public class RegionSelectButton : Button
{
    [SerializeField] private bool _startActive = false;
    [SerializeField] private LevelRegion _region;
    private static RegionSelectButton _activeButton;

    public override void Awake()
    {
        base.Awake();

        if (_activeButton == null && _startActive && IsInteractable)
        {
            _activeButton = this;
            IsActive = true;
            SetElementStates(SwappableElement.State.Active);
        }
    }

    public void OnButtonClick()
    {
        LevelSelectManager.Instance.SelectRegion(_region);
    }

    public override void OnPointerUp(PointerEventData eventData)
    {
        if (!IsInteractable || _activeButton == this) return;

        if (IsHovering)
        {
            // clicked this button
            if (_activeButton != null)
            {
                _activeButton.IsActive = false;
                _activeButton.SetElementStates(SwappableElement.State.Idle);
            }
            _activeButton = this;
            // this button already set active OnPointerDown()
        }
        else SetElementStates(SwappableElement.State.Idle);
    }
}
