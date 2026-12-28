using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

public class Button : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    public bool IsInteractable = true;
    public UnityEvent OnClickEvent;
    [SerializeField] private List<SwappableElement> _swappableElements;

    protected bool IsActive = false;
    protected bool IsHovering = false;

    public virtual void Awake()
    {
        if (!IsInteractable) SetElementStates(SwappableElement.State.Disabled);
        else SetElementStates(SwappableElement.State.Idle);
    }

    public virtual void OnPointerClick(PointerEventData eventData)
    {
        if (!IsInteractable) return;
        OnClickEvent.Invoke();
    }

    public virtual void OnPointerEnter(PointerEventData eventData)
    {
        if (!IsInteractable) return;
        IsHovering = true;
        if (!IsActive) SetElementStates(SwappableElement.State.Hover);
    }

    public virtual void OnPointerExit(PointerEventData eventData)
    {
        if (!IsInteractable) return;
        IsHovering = false;
        if (!IsActive) SetElementStates(SwappableElement.State.Idle);
    }

    public virtual void OnPointerDown(PointerEventData eventData)
    {
        if (!IsInteractable) return;
        IsActive = true;
        SetElementStates(SwappableElement.State.Active);
    }

    public virtual void OnPointerUp(PointerEventData eventData)
    {
        if (!IsInteractable) return;
        IsActive = false;
        if (IsHovering) SetElementStates(SwappableElement.State.Hover);
        else SetElementStates(SwappableElement.State.Idle);
    }

    protected void SetActive(bool active)
    {
        IsActive = active;
        if (active) SetElementStates(SwappableElement.State.Active);
        else SetElementStates(SwappableElement.State.Idle);
    }

    private void SetElementStates(SwappableElement.State state)
    {
        foreach (SwappableElement element in _swappableElements)
        {
            element.SetState(state);
        }
    }
}
