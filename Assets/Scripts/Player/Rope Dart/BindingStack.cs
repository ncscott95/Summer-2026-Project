using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class BindingStack : MonoBehaviour
{
    private static RopeDartSystem _ropeDartSystem;
    public void Initialize(RopeDartSystem system) => _ropeDartSystem = system;

    // Units are used only for calculating behind-the-scenes "costs" of wrapping and binding.
    // These are not the same as physical length, but will be directly proportional to it.
    public const int MaxAllBindUnits = 3;

    public BindingGraphData BindingGraph { get; private set; }

    // these work in backwards order: if the top binding is Dragon, the next binding down must be Belt to prime
    private static readonly List<KeyValuePair<BindingID, List<BindingID>>> _primingBindings = new List<KeyValuePair<BindingID, List<BindingID>>>
    {
        new KeyValuePair<BindingID, List<BindingID>>(BindingID.Dragon, new List<BindingID> { BindingID.DarkScorpion, BindingID.DarkBelt }),
        new KeyValuePair<BindingID, List<BindingID>>(BindingID.DarkDragon, new List<BindingID> { BindingID.Scorpion, BindingID.Belt }),
        new KeyValuePair<BindingID, List<BindingID>>(BindingID.Necklace, new List<BindingID> { BindingID.DarkDragon, BindingID.DarkNecklace }),
        new KeyValuePair<BindingID, List<BindingID>>(BindingID.DarkNecklace, new List<BindingID> { BindingID.Dragon, BindingID.Necklace }),
        new KeyValuePair<BindingID, List<BindingID>>(BindingID.Scorpion, new List<BindingID> { BindingID.DarkDragon, BindingID.DarkNecklace }),
        new KeyValuePair<BindingID, List<BindingID>>(BindingID.DarkScorpion, new List<BindingID> { BindingID.Dragon, BindingID.Necklace }),
        new KeyValuePair<BindingID, List<BindingID>>(BindingID.Belt, new List<BindingID> { BindingID.DarkScorpion, BindingID.DarkBelt }),
        new KeyValuePair<BindingID, List<BindingID>>(BindingID.DarkBelt, new List<BindingID> { BindingID.Scorpion, BindingID.Belt }),
        // new KeyValuePair<BindingID, List<BindingID>>(BindingID.Manacle, new List<BindingID> { BindingID.Manacle }),
        // new KeyValuePair<BindingID, List<BindingID>>(BindingID.Overlord, new List<BindingID> { BindingID.Overlord }),
    };

    void Awake()
    {
        BindingGraph = JsonUtility.FromJson<BindingGraphData>(Resources.Load<TextAsset>("BindingGraph").text);
    }

    public BindingGraphConnection GetValidConnection(InputType bindingInput)
    {
        if (_ropeDartSystem.CurrentState.BindingStack.Count > 0)
        {
            BindingID lastBindingId = _ropeDartSystem.CurrentState.BindingStack[_ropeDartSystem.CurrentState.BindingStack.Count - 1].ID;
            BindingGraphNode lastBindingNode = BindingGraph.Nodes.Find(n => n.ID == lastBindingId);

            List<BindingGraphConnection> possibleConnections = lastBindingNode.Connections.FindAll(c => c.Input == bindingInput);
            if (possibleConnections.Count == 0)
            {
                Debug.LogWarning($"No connections found for input {bindingInput} from binding {lastBindingId}.");
                return null;
            }

            foreach (BindingGraphConnection connection in possibleConnections)
            {
                if (CanUseConnection(connection))
                {
                    return connection;
                }
            }

            Debug.LogWarning($"No valid connections could be used for input {bindingInput} from binding {lastBindingId}.");
            return null;
        }
        else
        {
            _ropeDartSystem.CurrentState.BindingStack.Add(new BindingStackElement(BindingID.Idle, 0));
            return null;
        }
    }

    private bool CanUseConnection(BindingGraphConnection connection)
    {
        if (MaxAllBindUnits - GetAllTotalUnitCost() < connection.UnitCost)
        {
            Debug.Log($"FAIL: Cannot use connection {connection.Nickname} because {connection.UnitCost} units would exceed remaining {MaxAllBindUnits - GetAllTotalUnitCost()} all units.");
            return false;
        }
        
        return true;
    }

    public void HandleConnection(BindingGraphConnection connection)
    {
        if (connection.FlipsLeadAnchor) _ropeDartSystem.FlipLeadAnchorSide();

        if (connection.Input == InputType.Cast)
        {
            RemoveLastBindingWithId(BindingID.Spin);
            RemoveLastBindingWithId(BindingID.Retrieve);
            HandleCastUnwind();
            ScoringSystem.Instance.AddEntry(connection.Nickname, connection.BasePoints);
        }
        else if ((int)connection.Input >= 10) // if input is any type of Twine
        {
            RemoveLastBindingWithId(BindingID.Spin);
            RemoveLastBindingWithId(BindingID.Retrieve);

            if (connection.ID == ConnectionID.ElbowShot)
            {
                HandleCastUnwind();
                ScoringSystem.Instance.AddEntry(connection.Nickname, connection.BasePoints);
            }
            else if ((int)connection.ID >= 10 && (int)connection.ID < 20) // if connection is any type of wrap
            {
                // figure out if the newest binding should be set dark or light based on the previous binding
                // if there is no previous wrap binding, use the default version based on whether the player is lead or anchor side
                bool shouldBeDark;
                int darkCheck = IsDarkFromPreviousWrapBinding(connection);
                if (darkCheck != 0) shouldBeDark = darkCheck == -1;
                else shouldBeDark = IsDarkFromLeadAnchorSide(connection);

                if (shouldBeDark) _ropeDartSystem.SetAnimatorDarkTrigger();
                string newBindingNickname = shouldBeDark ? "Dark " + connection.Nickname : connection.Nickname;
                SetBindingDarkAtIndex(_ropeDartSystem.CurrentState.BindingStack.Count - 1, shouldBeDark);
                _ropeDartSystem.SetPrimedBindingRange(DetectPrimedBindings());
                ScoringSystem.Instance.AddEntry(newBindingNickname, connection.BasePoints);
            }
        }
        else if (connection.Input == InputType.Nothing)
        {
            if (connection.Nickname == "Spin")
            {
                BindingID previousBindingId = _ropeDartSystem.CurrentState.BindingStack[_ropeDartSystem.CurrentState.BindingStack.Count - 2].ID;
                if (previousBindingId == BindingID.Retrieve)
                {
                    RemoveLastBindingWithId(BindingID.Retrieve);
                    // do not decay multiplier on first spin after retrieve
                    // ScoringSystem.Instance.DoMultiplierDecay();
                }
                else if (previousBindingId == BindingID.Spin)
                {
                    RemoveLastBindingWithId(BindingID.Spin);
                    ScoringSystem.Instance.DoMultiplierDecay();
                }
            }
            else if (connection.Nickname == "Retrieve")
            {
                RemoveLastBindingWithId(BindingID.Cast);
                ScoringSystem.Instance.ClearQueue();
            }
        }
        else
        {
            Debug.LogWarning($"Unhandled input {connection.Input} for binding {connection.Nickname}");
        }
    }

    // -1 = dark, 0 = cannot determine, 1 = light
    private int IsDarkFromPreviousWrapBinding(BindingGraphConnection connection)
    {
        int shouldBeDark = 0;
        BindingStackElement previousElement = _ropeDartSystem.CurrentState.BindingStack[_ropeDartSystem.CurrentState.BindingStack.Count - 2];
        BindingID lightBindingID = connection.ToNodeID;
        BindingID darkBindingID = (BindingID)((int)connection.ToNodeID + 10);

        KeyValuePair<BindingID, List<BindingID>> lightPrimingBindings = _primingBindings.Find(p => p.Key == lightBindingID);
        KeyValuePair<BindingID, List<BindingID>> darkPrimingBindings = _primingBindings.Find(p => p.Key == darkBindingID);

        if (lightPrimingBindings.Value != null && lightPrimingBindings.Value.Contains(previousElement.ID))
        {
            shouldBeDark = 1;
        }
        else if (darkPrimingBindings.Value != null && darkPrimingBindings.Value.Contains(previousElement.ID))
        {
            shouldBeDark = -1;
        }

        return shouldBeDark;
    }

    // lead:   dragon = dark,  necklace = light, scorpion = dark,  belt = dark
    // anchor: dragon = light, necklace = dark,  scorpion = light, belt = light
    private bool IsDarkFromLeadAnchorSide(BindingGraphConnection connection)
    {
        if (connection.DefaultsToDark) return _ropeDartSystem.CurrentState.IsLeadSide;
        else return !_ropeDartSystem.CurrentState.IsLeadSide;
    }

    // working backwards from the top binding, check if the binding below it is a valid priming binding
    // once an invalid priming binding is found, stop checking and set the primed binding range to the last valid priming binding found
    // if the first pair of bindings checked is invalid, start over at the next binding down
    // if no valid priming bindings are found, set the primed binding range to (-1, -1)
    private (int start, int end) DetectPrimedBindings()
    {
        int topValidPrimingIndex = -1;
        int lastValidPrimingIndex = -1;

        for (int i = _ropeDartSystem.CurrentState.BindingStack.Count - 1; i > 0; --i)
        {
            BindingStackElement currentBinding = _ropeDartSystem.CurrentState.BindingStack[i];
            BindingStackElement previousBinding = _ropeDartSystem.CurrentState.BindingStack[i - 1];
            KeyValuePair<BindingID, List<BindingID>> primingBinding = _primingBindings.Find(p => p.Key == currentBinding.ID);

            if (primingBinding.Value.Contains(previousBinding.ID))
            {
                if (topValidPrimingIndex == -1) topValidPrimingIndex = i;
                lastValidPrimingIndex = i - 1;

                // TODO: this hard codes primings to only ever be two bindings long
                return (lastValidPrimingIndex, topValidPrimingIndex);
            }
            else if (lastValidPrimingIndex != -1)
            {
                return (lastValidPrimingIndex, topValidPrimingIndex);
            }
        }

        return (-1, -1);
    }

    private void HandleCastUnwind()
    {
        int topNonCastIndex = _ropeDartSystem.CurrentState.BindingStack.FindLastIndex(b => b.ID != BindingID.Cast);
        int primedBindingCount = _ropeDartSystem.CurrentState.PrimedBindingRange.end - _ropeDartSystem.CurrentState.PrimedBindingRange.start + 1;
        if (topNonCastIndex == _ropeDartSystem.CurrentState.PrimedBindingRange.end && primedBindingCount > 1)
        {
            for (int i = 0; i < primedBindingCount; i++)
            {
                RemoveBindingAtIndex(_ropeDartSystem.CurrentState.PrimedBindingRange.start);
            }
            _ropeDartSystem.SetPrimedBindingRange((-1, -1));
        }
    }

    private void SetBindingDarkAtIndex(int index, bool setIsDark)
    {
        if (index >= 0 && index < _ropeDartSystem.CurrentState.BindingStack.Count)
        {
            BindingStackElement binding = _ropeDartSystem.CurrentState.BindingStack[index];
            int bindingIdInt = (int)binding.ID;
            if (!binding.IsDark && setIsDark)
            {
                BindingID lightBindingId = (BindingID)(bindingIdInt + 10);
                binding.ID = lightBindingId;
                _ropeDartSystem.CurrentState.BindingStack[index] = binding;
            }
            else if (binding.IsDark && !setIsDark)
            {
                BindingID darkBindingId = (BindingID)(bindingIdInt - 10);
                binding.ID = darkBindingId;
                _ropeDartSystem.CurrentState.BindingStack[index] = binding;
            }
        }
    }

    private void RemoveBindingAtIndex(int index)
    {
        if (index >= 0 && index < _ropeDartSystem.CurrentState.BindingStack.Count)
        {
            _ropeDartSystem.CurrentState.BindingStack.RemoveAt(index);
        }
    }

    private bool RemoveLastBindingWithId(BindingID nodeId)
    {
        int lastIndex = _ropeDartSystem.CurrentState.BindingStack.FindLastIndex(b => b.ID == nodeId);
        if (lastIndex != -1)
        {
            _ropeDartSystem.CurrentState.BindingStack.RemoveAt(lastIndex);
            return true;
        }
        return false;
    }

    private int GetAllTotalUnitCost()
    {
        int totalCost = 0;
        foreach (var point in _ropeDartSystem.CurrentState.BindingStack)
        {
            totalCost += point.UnitCost;
        }
        return totalCost;
    }

    public string CurrentBindingsToString()
    {
        return string.Join(", ", _ropeDartSystem.CurrentState.BindingStack.Select(b => $"{b.ID} ({b.UnitCost})"));
    }
}

[System.Serializable]
public struct BindingStackElement
{
    public BindingID ID;
    public readonly bool IsDark => (int)ID >= 20 && (int)ID < 30;
    public int UnitCost;

    public BindingStackElement(BindingID id, int unitCost)
    {
        ID = id;
        UnitCost = unitCost;
    }
}
