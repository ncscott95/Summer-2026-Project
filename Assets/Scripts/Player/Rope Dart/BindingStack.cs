using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class BindingStack : Singleton<BindingStack>
{
    public List<BindingStackElement> AllCurrentBindings { get; private set; } = new List<BindingStackElement>();
    public (int start, int end) PrimedBindingRange { get; private set; } = (-1, -1);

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

    public override void Awake()
    {
        base.Awake();

        BindingGraph = JsonUtility.FromJson<BindingGraphData>(Resources.Load<TextAsset>("BindingGraph").text);
    }

    public BindingGraphConnection TryPushBinding(InputType bindingInput)
    {
        if (AllCurrentBindings.Count > 0)
        {
            BindingID lastBindingId = AllCurrentBindings[AllCurrentBindings.Count - 1].ID;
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
                    OnSuccessfulGraphConnection(connection);
                    RopeDartStatusUI.Instance.UpdateStatusUI();
                    return connection;
                }
            }

            Debug.LogWarning($"No valid connections could be used for input {bindingInput} from binding {lastBindingId}.");
            return null;
        }
        else
        {
            AllCurrentBindings.Add(new BindingStackElement(BindingID.Idle, 0));
            RopeDartStatusUI.Instance.UpdateStatusUI();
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

    private void OnSuccessfulGraphConnection(BindingGraphConnection connection)
    {
        BindingStackElement newElement = new BindingStackElement(connection.ToNodeID, connection.UnitCost);
        AllCurrentBindings.Add(newElement);

        if (connection.FlipsLeadAnchor) RopeDartManager.Instance.FlipLeadAnchor();

        if (connection.Input == InputType.Start)
        {
            // required to start first animation after starting the level
            RopeDartVisualManager.Instance.StartAnimation(connection.Animation);
        }
        else if (connection.Input == InputType.Cast)
        {
            RemoveLastBindingWithId(BindingID.Spin);
            RemoveLastBindingWithId(BindingID.Retrieve);
            HandleCastUnwind();
            ScoringSystem.Instance.AddEntry(connection.Nickname, connection.BasePoints);
            RopeDartManager.Instance.ResetHitCount();
        }
        else if ((int)connection.Input >= 10) // if input is any type of Twine
        {
            RemoveLastBindingWithId(BindingID.Spin);
            RemoveLastBindingWithId(BindingID.Retrieve);

            if (connection.ID == ConnectionID.ElbowShot)
            {
                HandleCastUnwind();
                ScoringSystem.Instance.AddEntry(connection.Nickname, connection.BasePoints);
                RopeDartManager.Instance.ResetHitCount();
            }
            else if (connection.ID == ConnectionID.Dragon || connection.ID == ConnectionID.Necklace || connection.ID == ConnectionID.Scorpion || connection.ID == ConnectionID.Belt)
            {
                // TODO: figure out if the newest binding should be set dark or light based on the previous binding and the current lead/anchor side
                bool shouldBeDark = false;
                BindingStackElement previousElement = AllCurrentBindings[AllCurrentBindings.Count - 2];
                BindingID lightBindingID = connection.ToNodeID;
                BindingID darkBindingID = (BindingID)((int)connection.ToNodeID + 10);

                KeyValuePair<BindingID, List<BindingID>> lightPrimingBindings = _primingBindings.Find(p => p.Key == lightBindingID);
                KeyValuePair<BindingID, List<BindingID>> darkPrimingBindings = _primingBindings.Find(p => p.Key == darkBindingID);

                if (lightPrimingBindings.Value != null && lightPrimingBindings.Value.Contains(previousElement.ID))
                {
                    shouldBeDark = false;
                }
                else if (darkPrimingBindings.Value != null && darkPrimingBindings.Value.Contains(previousElement.ID))
                {
                    RopeDartVisualManager.Instance.SetDarkTrigger();
                    shouldBeDark = true;
                }
                else
                {
                    // if there is no previous wrap binding, use the default version based on whether the player is lead or anchor side
                    // lead:   dragon = dark,  necklace = light, scorpion = dark,  belt = dark
                    // anchor: dragon = light, necklace = dark,  scorpion = light, belt = light

                    if (connection.ID == ConnectionID.Dragon || connection.ID == ConnectionID.Scorpion || connection.ID == ConnectionID.Belt)
                    {
                        if (RopeDartManager.Instance.IsLeadSide) RopeDartVisualManager.Instance.SetDarkTrigger();
                        shouldBeDark = RopeDartManager.Instance.IsLeadSide;
                    }
                    else if (connection.ID == ConnectionID.Necklace)
                    {
                        if (!RopeDartManager.Instance.IsLeadSide) RopeDartVisualManager.Instance.SetDarkTrigger();
                        shouldBeDark = !RopeDartManager.Instance.IsLeadSide;
                    }
                }

                string newBindingNickname = shouldBeDark ? "Dark " + connection.Nickname : connection.Nickname;
                SetBindingDarkAtIndex(AllCurrentBindings.Count - 1, shouldBeDark);
                DetectPrimedBindings();
                ScoringSystem.Instance.AddEntry(newBindingNickname, connection.BasePoints);
            }
        }
        else if (connection.Input == InputType.Nothing)
        {
            if (connection.Nickname == "Spin")
            {
                BindingID previousBindingId = AllCurrentBindings[AllCurrentBindings.Count - 2].ID;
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

    // working backwards from the top binding, check if the binding below it is a valid priming binding
    // once an invalid priming binding is found, stop checking and set the primed binding range to the last valid priming binding found
    // if the first pair of bindings checked is invalid, start over at the next binding down
    // if no valid priming bindings are found, set the primed binding range to (-1, -1)
    public void DetectPrimedBindings()
    {
        int topValidPrimingIndex = -1;
        int lastValidPrimingIndex = -1;

        for (int i = AllCurrentBindings.Count - 1; i > 0; --i)
        {
            BindingStackElement currentBinding = AllCurrentBindings[i];
            BindingStackElement previousBinding = AllCurrentBindings[i - 1];
            KeyValuePair<BindingID, List<BindingID>> primingBinding = _primingBindings.Find(p => p.Key == currentBinding.ID);

            if (primingBinding.Value.Contains(previousBinding.ID))
            {
                if (topValidPrimingIndex == -1) topValidPrimingIndex = i;
                lastValidPrimingIndex = i - 1;

                // TODO: this hard codes primings to only ever be two bindings long
                PrimedBindingRange = (lastValidPrimingIndex, topValidPrimingIndex);
                break;
            }
            else if (lastValidPrimingIndex != -1)
            {
                PrimedBindingRange = (lastValidPrimingIndex, topValidPrimingIndex);
                break;
            }
        }

        if (lastValidPrimingIndex == -1)
        {
            PrimedBindingRange = (-1, -1);
        }

        string primedBindingsString = PrimedBindingRange.start != -1 && PrimedBindingRange.end != -1
            ? string.Join(", ", AllCurrentBindings.GetRange(PrimedBindingRange.start, PrimedBindingRange.end - PrimedBindingRange.start + 1).Select(b => b.ID.ToString()))
            : "None";
        Debug.Log($"Primed bindings: {primedBindingsString}");
    }

    public void HandleCastUnwind()
    {
        int topNonCastIndex = AllCurrentBindings.FindLastIndex(b => b.ID != BindingID.Cast);
        int primedBindingCount = PrimedBindingRange.end - PrimedBindingRange.start + 1;
        if (topNonCastIndex == PrimedBindingRange.end && primedBindingCount > 1)
        {
            for (int i = 0; i < primedBindingCount; i++)
            {
                RemoveBindingAtIndex(PrimedBindingRange.start);
            }
            PrimedBindingRange = (-1, -1);
        }
        RopeDartStatusUI.Instance.UpdateStatusUI();
    }

    public void SetBindingDarkAtIndex(int index, bool setIsDark)
    {
        if (index >= 0 && index < AllCurrentBindings.Count)
        {
            BindingStackElement binding = AllCurrentBindings[index];
            int bindingIdInt = (int)binding.ID;
            if (!binding.IsDark && setIsDark)
            {
                BindingID lightBindingId = (BindingID)(bindingIdInt + 10);
                binding.ID = lightBindingId;
                AllCurrentBindings[index] = binding;
            }
            else if (binding.IsDark && !setIsDark)
            {
                BindingID darkBindingId = (BindingID)(bindingIdInt - 10);
                binding.ID = darkBindingId;
                AllCurrentBindings[index] = binding;
            }
        }
    }

    public void RemoveBindingAtIndex(int index)
    {
        if (index >= 0 && index < AllCurrentBindings.Count)
        {
            AllCurrentBindings.RemoveAt(index);
        }
    }

    public bool RemoveLastBindingWithId(BindingID nodeId)
    {
        int lastIndex = AllCurrentBindings.FindLastIndex(b => b.ID == nodeId);
        if (lastIndex != -1)
        {
            AllCurrentBindings.RemoveAt(lastIndex);
            return true;
        }
        return false;
    }

    public void ClearBindings()
    {
        AllCurrentBindings.Clear();
        RopeDartStatusUI.Instance.UpdateStatusUI();
    }

    public int GetAllTotalUnitCost()
    {
        int totalCost = 0;
        foreach (var point in AllCurrentBindings)
        {
            totalCost += point.UnitCost;
        }
        return totalCost;
    }

    public string CurrentBindingsToString()
    {
        return string.Join(", ", AllCurrentBindings.Select(b => $"{b.ID} ({b.UnitCost})"));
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
