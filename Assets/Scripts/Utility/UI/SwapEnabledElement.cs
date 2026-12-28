using UnityEngine;

public class SwapEnabledElement : SwappableElement
{
    [SerializeField] private MonoBehaviour _component;
    [SerializeField] private bool _idleActive;
    [SerializeField] private bool _hoverActive;
    [SerializeField] private bool _activeActive;
    [SerializeField] private bool _disabledActive;

    public override void SetState(State state)
    {
        base.SetState(state);

        _component.enabled = state switch
        {
            State.Idle => _idleActive,
            State.Hover => _hoverActive,
            State.Active => _activeActive,
            State.Disabled => _disabledActive,
            _ => throw new System.ArgumentOutOfRangeException(nameof(state), state, null)
        };
    }
}
