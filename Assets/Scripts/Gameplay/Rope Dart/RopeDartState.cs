using System.Collections.Generic;

public interface IRopeDartState
{
    public InputType BufferedInput { get; }
    public List<BindingStackElement> BindingStack { get; }
    public (int start, int end) PrimedBindingRange { get; }
    public bool IsLeadSide { get; }
    public string CurrentAnimation { get; }
    public int TargetsHit { get; }
}

public sealed class RopeDartState : IRopeDartState
{
    public InputType BufferedInput { get; set; } = InputType.Nothing;
    public List<BindingStackElement> BindingStack { get; set; } = new List<BindingStackElement>();
    public (int start, int end) PrimedBindingRange { get; set; } = (-1, -1);
    public bool IsLeadSide { get; set; } = true;
    public string CurrentAnimation { get; set; } = "";
    public int TargetsHit { get; set; } = 0;
}
