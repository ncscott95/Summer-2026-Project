using UnityEngine;

public class RopeDartSystem : Singleton<RopeDartSystem>
{
    [SerializeField] private RopeDartVisualManager _ropeDartVisualManager;
    [SerializeField] private RopeDartInputController _ropeDartInputController;
    [SerializeField] private BindingStack _bindingStack;
    [SerializeField] private RopeDartStatusUI _ropeDartStatusUI;
    [SerializeField] private ScoringSystem _scoringSystem;

    private readonly RopeDartState _currentState = new RopeDartState();
    public IRopeDartState CurrentState => _currentState;

    public void InitializeSystem()
    {
        _ropeDartVisualManager.Initialize(this);
        _ropeDartInputController.Initialize(this);
        _bindingStack.Initialize(this);
        _ropeDartStatusUI.Initialize(this);
    }

    public void StartSystem()
    {
        _currentState.BufferedInput = InputType.Nothing;
        _currentState.BindingStack.Add(new BindingStackElement(BindingID.Idle, 0));

        _ropeDartVisualManager.SetIsAnimating(true);
        _ropeDartVisualManager.StartAnimation("Spin");

        ExecuteInput(InputType.Start);
    }

    public void SetBufferedInput(InputType input) => _currentState.BufferedInput = input;
    public void FlipLeadAnchorSide() => _currentState.IsLeadSide = !_currentState.IsLeadSide;
    public void SetPrimedBindingRange((int start, int end) values) => _currentState.PrimedBindingRange = values;
    public void SetCurrentAnimation(string animation) => _currentState.CurrentAnimation = animation;
    public void SetAnimatorDarkTrigger() => _ropeDartVisualManager.SetDarkTrigger();

    private BindingGraphConnection ExecuteInput(InputType input)
    {
        BindingGraphConnection connection = _bindingStack.GetValidConnection(input);
        if (connection == null) return null;

        BindingStackElement newElement = new BindingStackElement(connection.ToNodeID, connection.UnitCost);
        _currentState.BindingStack.Add(newElement);

        _bindingStack.HandleConnection(connection);

        _ropeDartStatusUI.UpdateStatusUI();
        // _scoringSystem.AddEntry(connection.Nickname, connection.BasePoints);

        return connection;
    }

    public void HandleDragonTwine()
    {
        BindingGraphConnection connection = ExecuteInput(_currentState.BufferedInput);
        if (connection == null)
        {
            _currentState.BufferedInput = InputType.Nothing;
            return;
        }

        Cleanup(connection, InputType.Nothing);
    }

    public void OnAnimationEnd()
    {
        BindingGraphConnection connection;

        // trying to bind to Dragon from Spin triggers at 0.75 normalized time
        // if input happened between 0.75 and 1.0, continue spinning but keep the buffered binding
        if (_currentState.CurrentAnimation == "Spin" && _currentState.BufferedInput == InputType.TwineDown)
        {
            connection = ExecuteInput(InputType.Nothing);

            Cleanup(connection, InputType.TwineDown);
        }
        else
        {
            connection = ExecuteInput(_currentState.BufferedInput);
            if (connection == null) connection = ExecuteInput(InputType.Nothing);

            Cleanup(connection, InputType.Nothing);
        }
    }

    public void Cleanup(BindingGraphConnection connection, InputType inputToBuffer)
    {
        _currentState.BufferedInput = inputToBuffer;
        _ropeDartVisualManager.NextAnimation(connection);
    }

    public void StopSystem()
    {
        _ropeDartVisualManager.SetIsAnimating(false);
    }
}
