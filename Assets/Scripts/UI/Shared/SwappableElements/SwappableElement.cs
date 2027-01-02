using UnityEngine;
using UnityEngine.UI;

public class SwappableElement : MonoBehaviour
{
    public enum State
    {
        Idle,
        Hover,
        Active,
        Disabled,
    }

    public State CurrentState { get; private set; }

    public virtual void SetState(State state)
    {
        CurrentState = state;
    }
}
