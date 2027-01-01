using UnityEngine;

// TODO: maybe rename to RopeDartInputHandler
public class RopeDartInputController : MonoBehaviour
{
    private static RopeDartSystem _ropeDartSystem;
    public void Initialize(RopeDartSystem system) => _ropeDartSystem = system;

    private const float DartDirectionBufferDuration = 0.1f;
    private const float TwineBufferDuration = 0.1f;
    private const float DirectionDeadzone = 0.5f;

    // Combined input timing buffers
    // private readonly InputBuffer<Vector2> _dartDirectionBuffer = new(DartDirectionBufferDuration, (direction) => TryTurn(direction));
    private readonly InputBuffer<Vector2> _dartDirectionBuffer = new(DartDirectionBufferDuration, null);
    private readonly InputBuffer _twineBuffer = new(TwineBufferDuration, () => TryTwineSimple());

    void Update()
    {
        InputBufferList.TickAll(Time.deltaTime);
    }

    public void HandleCastInput()
    {
        _ropeDartSystem.SetBufferedInput(InputType.Cast);
    }

    public void HandleTwineInput()
    {
        if (_dartDirectionBuffer.Interrupt())
        {
            HelperTwineWithDirection(_dartDirectionBuffer.GetLastBufferedInput());
        }
        else
        {
            _twineBuffer.StartBuffer();
        }
    }

    private static void TryTwineSimple()
    {
        _ropeDartSystem.SetBufferedInput(InputType.TwineBack);
    }

    public void HandleDartDirectionInput(Vector2 input)
    {
        if (input.magnitude < DirectionDeadzone)
        {
            return;
        }
        if (_twineBuffer.Interrupt())
        {
            HelperTwineWithDirection(input);
        }
        else
        {
            _dartDirectionBuffer.StartBuffer(input);
        }
    }

    private void HelperTwineWithDirection(Vector2 direction)
    {
        InputType bindingInput = InputType.Twine;

        // 0 = right, 90 = up, 180 = left, 270 = down
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        if (angle < 0) angle += 360f;

        // perfect 45 degree bindings default to east and west
        if (angle <= 45f || angle >= 315f) bindingInput = _ropeDartSystem.CurrentState.IsLeadSide ? InputType.TwineFront : InputType.TwineBack;
        else if (angle > 45f && angle < 135f) bindingInput = InputType.TwineUp;
        else if (angle >= 135f && angle <= 225f) bindingInput = _ropeDartSystem.CurrentState.IsLeadSide ? InputType.TwineBack : InputType.TwineFront;
        else if (angle > 225f && angle < 315f) bindingInput = InputType.TwineDown;

        _ropeDartSystem.SetBufferedInput(bindingInput);
    }
}

public enum InputType
{
    // Negative: Data management
    Empty = -2,
    Start = -1,

    // 0-9: Basic actions
    Nothing = 0,
    Cast = 1,
    Unstuck = 2,

    // 10-19: Twine actions
    Twine = 10,
    TwineUp = 11,
    TwineDown = 12,
    TwineFront = 13,
    TwineBack = 14,
}
