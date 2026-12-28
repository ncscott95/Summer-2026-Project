using UnityEngine;
using UnityEngine.EventSystems;

public abstract class OptionGroupButton : Button
{
    [SerializeField] private bool _startActive = false;
    private static OptionGroupButton _activeButton;

    public override void Awake()
    {
        base.Awake();

        if (_activeButton != null && _startActive)
        {
            Debug.LogWarning($"Multiple button options set as initially active: {_activeButton.gameObject.name}, {gameObject.name}");
            return;
        }

        if (_startActive && IsInteractable)
        {
            _activeButton = this;
            SetActive(true);
        }
    }

    public override void OnPointerUp(PointerEventData eventData)
    {
        if (!IsInteractable || _activeButton == this) return;

        // if true, clicked this button
        if (IsHovering)
        {
            if (_activeButton != null)
            {
                _activeButton.SetActive(false);
            }
            _activeButton = this;
            // this button already set active in OnPointerDown()
        }
        else SetActive(false);
    }
}
