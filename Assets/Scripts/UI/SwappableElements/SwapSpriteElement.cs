using UnityEngine;
using UnityEngine.UI;

public class SwapSpriteElement : SwappableElement
{
    [SerializeField] private Image _image;
    [SerializeField] private Sprite _idleSprite;
    [SerializeField] private Sprite _hoverSprite;
    [SerializeField] private Sprite _activeSprite;
    [SerializeField] private Sprite _disabledSprite;

    public override void SetState(State state)
    {
        base.SetState(state);

        _image.sprite = state switch
        {
            State.Idle => _idleSprite,
            State.Hover => _hoverSprite,
            State.Active => _activeSprite,
            State.Disabled => _disabledSprite,
            _ => throw new System.ArgumentOutOfRangeException(nameof(state), state, null)
        };
    }
}
