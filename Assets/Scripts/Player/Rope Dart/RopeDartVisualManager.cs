using System.Collections;
using UnityEngine;

// TODO: probably rename to RopeDartAnimationHandler
public class RopeDartVisualManager : MonoBehaviour
{
    private static RopeDartSystem _ropeDartSystem;
    public void Initialize(RopeDartSystem system) => _ropeDartSystem = system;

    [SerializeField] private Animator _playerAnimator;

    public void SetIsAnimating(bool isAnimating)
    {
        _playerAnimator.speed = isAnimating ? 1f : 0f;
    }

    public void SetDarkTrigger()
    {
        _playerAnimator.SetTrigger("IsDark");
    }

    public void StartAnimation(string animation)
    {
        AnimatorStateInfo previousState = _playerAnimator.GetCurrentAnimatorStateInfo(0);
        _playerAnimator.SetTrigger(animation);
        _ropeDartSystem.SetCurrentAnimation(animation);
        StartCoroutine(AwaitAnimationEndCoroutine(previousState));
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
        if (_ropeDartSystem.CurrentState.CurrentAnimation == "Spin" && _ropeDartSystem.CurrentState.BufferedInput == InputType.TwineDown)
        {
            _ropeDartSystem.HandleDragonTwine();
            yield break;
        }

        while (_playerAnimator.GetCurrentAnimatorStateInfo(0).normalizedTime < 1f)
        {
            yield return null;
        }

        _ropeDartSystem.OnAnimationEnd();
    }

    public void NextAnimation(BindingGraphConnection connection)
    {
        AnimatorStateInfo previousState = _playerAnimator.GetCurrentAnimatorStateInfo(0);
        _playerAnimator.SetTrigger(connection.Animation);
        _ropeDartSystem.SetCurrentAnimation(connection.Animation);
        StartCoroutine(AwaitAnimationEndCoroutine(previousState));
    }
}
