using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class BindingGraphData
{
    public List<BindingGraphNode> Nodes = new List<BindingGraphNode>();

    public static BindingID ParseNodeID(string idString)
    {
        return idString switch
        {
            "" => BindingID.Empty,
            "." => BindingID.Empty,
            "Idle" => BindingID.Idle,
            "Spin" => BindingID.Spin,
            "Cast" => BindingID.Cast,
            "Retrieve" => BindingID.Retrieve,
            "Dragon" => BindingID.Dragon,
            "D Dragon" => BindingID.DarkDragon,
            "Necklace" => BindingID.Necklace,
            "D Necklace" => BindingID.DarkNecklace,
            "Scorpion" => BindingID.Scorpion,
            "D Scorpion" => BindingID.DarkScorpion,
            "Belt" => BindingID.Belt,
            "D Belt" => BindingID.DarkBelt,
            "Manacle" => BindingID.Manacle,
            "D Manacle" => BindingID.DarkManacle,
            "Overlord" => BindingID.Overlord,
            "D Overlord" => BindingID.DarkOverlord,
            "Stuck" => BindingID.Stuck,
            _ => throw new ArgumentException($"Unknown BindingID string: {idString}"),
        };
    }

    public static ConnectionID ParseConnectionID(string idString)
    {
        return idString switch
        {
            "" => ConnectionID.Empty,
            "Start" => ConnectionID.Start,
            "Spin" => ConnectionID.Spin,
            "Cast" => ConnectionID.Cast,
            "Retrieve" => ConnectionID.Retrieve,
            "Throw" => ConnectionID.Throw,
            "Unstuck" => ConnectionID.Unstuck,
            "Wrap" => ConnectionID.Wrap,
            "Dragon" => ConnectionID.Dragon,
            "Necklace" => ConnectionID.Necklace,
            "Scorpion" => ConnectionID.Scorpion,
            "Belt" => ConnectionID.Belt,
            "Manacle" => ConnectionID.Manacle,
            "Overlord" => ConnectionID.Overlord,
            "Elbow Shot" => ConnectionID.ElbowShot,
            "Knee Shot" => ConnectionID.KneeShot,
            "Dragon Shot" => ConnectionID.DragonShot,
            "Neck Shot" => ConnectionID.NeckShot,
            _ => throw new ArgumentException($"Unknown ConnectionID string: {idString}"),
        };
    }

    public static InputType ParseInputType(string input)
    {
        return input switch
        {
            "" => InputType.Empty,
            "(Start)" => InputType.Start,
            "(Nothing)" => InputType.Nothing,
            "Cast" => InputType.Cast,
            "Unstuck" => InputType.Unstuck,
            "Twine" => InputType.Twine,
            "Twine Up" => InputType.TwineUp,
            "Twine Down" => InputType.TwineDown,
            "Twine Front" => InputType.TwineFront,
            "Twine Back" => InputType.TwineBack,
            _ => throw new ArgumentException($"Unknown input type: {input}"),
        };
    }
}

[Serializable]
public class BindingGraphNode
{
    [SerializeField] private BindingID _id;
    [SerializeField] private List<BindingGraphConnection> _connections = new List<BindingGraphConnection>();

    public BindingID ID => _id;
    public List<BindingGraphConnection> Connections => _connections;
    public bool IsDark => (int)ID >= 20 && (int)ID < 30;

    public BindingGraphNode(BindingID id)
    {
        _id = id;
        _connections = new List<BindingGraphConnection>();
    }
}

[Serializable]
public class BindingGraphConnection
{
    [SerializeField] private ConnectionID _id;
    [SerializeField] private InputType _input;
    [SerializeField] private int _unitCost;
    [SerializeField] private bool _flipsLeadAnchor;
    [SerializeField] private bool _defaultsToDark;
    [SerializeField] private BindingID _toNodeID;
    [SerializeField] private string _animation;
    [SerializeField] private string _nickname;
    [SerializeField] private int _basePoints;

    public ConnectionID ID => _id;
    public InputType Input => _input;

    // Requirements
    public int UnitCost => _unitCost;

    // Outcomes
    public bool FlipsLeadAnchor => _flipsLeadAnchor;
    public bool DefaultsToDark => _defaultsToDark;
    public BindingID ToNodeID => _toNodeID;
    public string Animation => _animation;

    // Scoring
    public string Nickname => _nickname;
    public int BasePoints => _basePoints;

    public BindingGraphConnection(ConnectionID id, InputType input, int unitCost, bool flipsLeadAnchor, bool defaultsToDark, BindingID toNodeID, string animation, string nickname, int basePoints)
    {
        _id = id;
        _input = input;
        _unitCost = unitCost;
        _flipsLeadAnchor = flipsLeadAnchor;
        _defaultsToDark = defaultsToDark;
        _toNodeID = toNodeID;
        _animation = animation;
        _nickname = nickname;
        _basePoints = basePoints;
    }
}

public enum BindingID
{
    Empty = -1,

    // 0-9: Basic bindings
    Idle = 0,
    Spin = 1,
    Cast = 2,
    Retrieve = 3,
    Stuck = 4,

    // 10-19: "Light" wrap bindings
    Dragon = 10,
    Necklace = 11,
    Scorpion = 12,
    Belt = 13,
    Manacle = 14,
    Overlord = 15,

    // 20-29: "Dark" wrap bindings
    DarkDragon = 20,
    DarkNecklace = 21,
    DarkScorpion = 22,
    DarkBelt = 23,
    DarkManacle = 24,
    DarkOverlord = 25,
}

public enum ConnectionID
{
    Empty = -1,

    // 0-9: Basic actions
    Start = 0,
    Spin = 1,
    Cast = 2,
    Retrieve = 3,
    Throw = 4,
    Unstuck = 5,
    Wrap = 6,

    // 10-20: Advanced shot actions
    ElbowShot = 10,
    KneeShot = 11,

    // 15-19: Wrap shot actions
    DragonShot = 15,
    NeckShot = 16,

    // 20-29: Wrap actions
    Dragon = 20,
    Necklace = 21,
    Scorpion = 22,
    Belt = 23,
    Manacle = 24,
    Overlord = 25,
}
