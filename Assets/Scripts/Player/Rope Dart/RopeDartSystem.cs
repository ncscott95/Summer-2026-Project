using UnityEngine;

public class RopeDartSystem : Singleton<RopeDartSystem>
{
    [SerializeField] private RopeDartVisualManager _ropeDartVisualManager;
    [SerializeField] private RopeDartInputController _ropeDartInputController;
    [SerializeField] private BindingStack _bindingStack;
    [SerializeField] private RopeDartStatusUI _ropeDartStatusUI;
    private ScoringSystem _scoringSystem;

    private readonly RopeDartState _currentState = new RopeDartState();
    public IRopeDartState CurrentState => _currentState;
    public bool IsBufferedDragonFromSpin => _currentState.BufferedInput == InputType.TwineDown && _currentState.CurrentAnimation == "Spin";

    public void InitializeSystem()
    {
        _ropeDartVisualManager.Initialize(this);
        _ropeDartInputController.Initialize(this);
        _bindingStack.Initialize(this);

        _scoringSystem = ScoringSystem.Instance;
    }

    public void StartSystem()
    {
        _currentState.BufferedInput = InputType.Nothing;
        _currentState.BindingStack.Add(new BindingStackElement(BindingID.Idle, 0));

        _ropeDartVisualManager.SetIsAnimating(true);

        ExecuteInput(InputType.Start);
        _ropeDartVisualManager.StartAnimation("Spin");
    }

    public void SetBufferedInput(InputType input) => _currentState.BufferedInput = input;
    public void FlipLeadAnchorSide() => _currentState.IsLeadSide = !_currentState.IsLeadSide;
    public void SetPrimedBindingRange((int start, int end) values) => _currentState.PrimedBindingRange = values;
    public void SetCurrentAnimation(string animation) => _currentState.CurrentAnimation = animation;
    // TODO: replace hard-coded 1 with variable from player data
    public bool CanHitTarget() => _currentState.TargetsHit < 1;

    private BindingGraphConnection ExecuteInput(InputType input)
    {
        BindingGraphConnection connection = _bindingStack.GetValidConnection(input);
        if (connection == null) return null;

        BindingStackElement newElement = new BindingStackElement(connection.ToNodeID, connection.UnitCost);
        _currentState.BindingStack.Add(newElement);
        if (connection.FlipsLeadAnchor) _currentState.IsLeadSide = !_currentState.IsLeadSide;
        _bindingStack.ResolveStack(connection);

        if ((int)connection.ID >= 20 && (int)connection.ID < 30) // if connection is any type of wrap
        {
            SetPrimedBindingRange(_bindingStack.DetectPrimedBindings());
            bool shouldBeDark = _bindingStack.ShouldBeDark(connection);
            if (shouldBeDark) 
            {
                _ropeDartVisualManager.SetDarkTrigger();
                connection.Nickname = "Dark " + connection.Nickname;
            }
        }

        _ropeDartStatusUI.UpdateStatusUI(_currentState.BindingStack, _currentState.PrimedBindingRange);

        if (connection.BasePoints > 0) _scoringSystem.AddEntry(connection.Nickname, connection.BasePoints);
        else if (connection.ID == ConnectionID.Retrieve) _scoringSystem.ClearQueue();
        else if (connection.ID == ConnectionID.Spin) _scoringSystem.DoMultiplierDecay();

        if (connection.ID == ConnectionID.Retrieve) _currentState.TargetsHit = 0;

        return connection;
    }

    public void HandleDragonTwine()
    {
        // only called when trying to bind to Dragon from Spin, so we can assume the buffered input is TwineDown and the current animation is Spin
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
        if (IsBufferedDragonFromSpin)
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

    public void OnTargetHit(LevelTargetItem targetItem)
    {
        _currentState.TargetsHit++;
        _scoringSystem.AddEntry("Target Hit", targetItem.PointValue);
    }

    public void StopSystem()
    {
        _ropeDartVisualManager.SetIsAnimating(false);
    }
}
