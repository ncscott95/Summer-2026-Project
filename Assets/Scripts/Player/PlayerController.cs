using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public InputSystem_Actions Actions { get; private set; }
    [SerializeField] private RopeDartInputController _ropeDartInputController;

    void Awake()
    {
        Actions = new InputSystem_Actions();
    }

    public void OnEnable()
    {
        Actions.Player.Enable();

        // Actions.Player.Spin.performed += ctx => _ropeDartInputController.HandleSpinInput();
        Actions.Player.Cast.performed += ctx => _ropeDartInputController.HandleCastInput();
        Actions.Player.Twine.performed += ctx => _ropeDartInputController.HandleTwineInput();
        Actions.Player.DartDirection.performed += ctx => _ropeDartInputController.HandleDartDirectionInput(ctx.ReadValue<Vector2>());
    }

    public void OnDisable()
    {
        Actions.Player.Disable();

        // Actions.Player.Spin.performed -= ctx => _ropeDartInputController.HandleSpinInput();
        Actions.Player.Cast.performed -= ctx => _ropeDartInputController.HandleCastInput();
        Actions.Player.Twine.performed -= ctx => _ropeDartInputController.HandleTwineInput();
        Actions.Player.DartDirection.performed -= ctx => _ropeDartInputController.HandleDartDirectionInput(ctx.ReadValue<Vector2>());
    }
}
