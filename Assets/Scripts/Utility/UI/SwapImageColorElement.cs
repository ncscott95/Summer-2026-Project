using UnityEngine;
using UnityEngine.UI;

public class SwapImageColorElement : SwappableElement
{
    [SerializeField] private Image _image;
    [SerializeField] private Color _idleColor;
    [SerializeField] private Color _hoverColor;
    [SerializeField] private Color _activeColor;
    [SerializeField] private Color _disabledColor;

    public override void SetState(State state)
    {
        base.SetState(state);

        _image.color = state switch
        {
            State.Idle => _idleColor,
            State.Hover => _hoverColor,
            State.Active => _activeColor,
            State.Disabled => _disabledColor,
            _ => throw new System.ArgumentOutOfRangeException(nameof(state), state, null)
        };
    }
}
