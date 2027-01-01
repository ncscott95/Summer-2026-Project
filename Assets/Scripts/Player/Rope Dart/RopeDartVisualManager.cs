using System.Collections;
using UnityEngine;

public class RopeDartVisualManager : Singleton<RopeDartVisualManager>
{
    [SerializeField] private Animator _playerAnimator;

    private InputType _bufferedBinding = InputType.Nothing;
    private string _currentAnimation = "";

    public void SetIsAnimating(bool isAnimating)
    {
        _playerAnimator.speed = isAnimating ? 1f : 0f;
    }

    public void SetDarkTrigger()
    {
        _playerAnimator.SetTrigger("IsDark");
    }

    public void SetBufferedBinding(InputType binding)
    {
        Debug.Log($"Setting buffered binding to {binding}, current animation: {_currentAnimation}.");
        _bufferedBinding = binding;
    }

    public void StartAnimation(string animation)
    {
        AnimatorStateInfo previousState = _playerAnimator.GetCurrentAnimatorStateInfo(0);
        _playerAnimator.SetTrigger(animation);
        _currentAnimation = animation;
        _bufferedBinding = InputType.Nothing;
        StartCoroutine(AwaitAnimationEndCoroutine(previousState));
    }

    private void PushBufferedBinding()
    {
        AnimatorStateInfo previousState = _playerAnimator.GetCurrentAnimatorStateInfo(0);
        BindingGraphConnection connection;

        // trying to bind to Dragon from Spin triggers at 0.75 normalized time
        // if input happened between 0.75 and 1.0, continue spinning but keep the buffered binding
        if (_currentAnimation == "Spin" && _bufferedBinding == InputType.TwineDown)
        {
            connection = BindingStack.Instance.TryPushBinding(InputType.Nothing);

            _playerAnimator.SetTrigger(connection.Animation);

            _currentAnimation = connection.Animation;
            _bufferedBinding = InputType.TwineDown;

            StartCoroutine(AwaitAnimationEndCoroutine(previousState));
        }
        else
        {
            connection = BindingStack.Instance.TryPushBinding(_bufferedBinding);
            if (connection == null) connection = BindingStack.Instance.TryPushBinding(InputType.Nothing);

            _playerAnimator.SetTrigger(connection.Animation);

            _currentAnimation = connection.Animation;
            _bufferedBinding = InputType.Nothing;

            StartCoroutine(AwaitAnimationEndCoroutine(previousState));
        }
    }

    private IEnumerator AwaitAnimationEndCoroutine(AnimatorStateInfo previousState)
    {
        // Wait until the trigger starts a transition. The source state may already be at normalized time 1.
        yield return null;

        // prevent short-circuting the coroutine if the animator is still in the old animation state
        while (!_playerAnimator.IsInTransition(0) &&
            _playerAnimator.GetCurrentAnimatorStateInfo(0).fullPathHash == previousState.fullPathHash &&
            _playerAnimator.GetCurrentAnimatorStateInfo(0).normalizedTime >= previousState.normalizedTime)
        {
            yield return null;
        }

        // prevent short-circuiting the coroutine if the animator is still in transition to the new animation state
        while (_playerAnimator.IsInTransition(0))
        {
            yield return null;
        }

        while (_playerAnimator.GetCurrentAnimatorStateInfo(0).normalizedTime < 0.75f)
        {
            yield return null;
        }

        // allow transition to Dragon state from Spin at 0.75 normalized time
        if (_currentAnimation == "Spin" && _bufferedBinding == InputType.TwineDown)
        {
            HandleDragonTwine();
            yield break;
        }

        while (_playerAnimator.GetCurrentAnimatorStateInfo(0).normalizedTime < 1f)
        {
            yield return null;
        }

        OnAnimationEnd();
    }

    private void OnAnimationEnd()
    {
        PushBufferedBinding();
    }

    private void HandleDragonTwine()
    {
        AnimatorStateInfo previousState = _playerAnimator.GetCurrentAnimatorStateInfo(0);

        BindingGraphConnection connection = BindingStack.Instance.TryPushBinding(_bufferedBinding);
        if (connection == null)
        {
            _bufferedBinding = InputType.Nothing;
            return;
        }

        _playerAnimator.SetTrigger(connection.Animation);

        _currentAnimation = connection.Animation;
        _bufferedBinding = InputType.Nothing;
        StartCoroutine(AwaitAnimationEndCoroutine(previousState));
    }
}
