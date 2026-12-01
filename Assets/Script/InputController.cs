using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.InputSystem;

public class InputController : MonoBehaviour
{
    [SerializeField] InputActionReference _moveInput;
    [SerializeField] InputActionReference _lookInput;
    [SerializeField] InputActionReference _ScrollUpInput;
    [SerializeField] InputActionReference _ScrollDownInput;
    [SerializeField] InputActionReference _jumpInput;
    [SerializeField] InputActionReference _CrouchInput;
    [SerializeField] InputActionReference _attackInput;
    [SerializeField] InputActionReference _ReloadInput;
    [SerializeField] InputActionReference _SecondaryInput;
    [SerializeField] InputActionReference _InteractInput;
    [SerializeField] InputActionReference _SprintInput;
    [SerializeField] InputActionReference _dashInput;
    
    public Vector2 moveDirection => _moveInput.action.ReadValue<Vector2>();
    public Vector2 lookDirection => _lookInput.action.ReadValue<Vector2>();
    public float ScrollUpValue => _ScrollUpInput.action.ReadValue<float>();
    public float ScrollDownValue => _ScrollDownInput.action.ReadValue<float>();
    public float ScrollAxis => _ScrollUpInput.action.ReadValue<float>() - _ScrollDownInput.action.ReadValue<float>();
    public bool jumpPressed => _jumpInput.action.WasPressedThisFrame();
    public bool CrouchPressed => _CrouchInput.action.WasPressedThisFrame();
    public bool attackPressed => _attackInput.action.WasPressedThisFrame();
    public bool ZoomPressed => _SecondaryInput.action.IsPressed();
    public bool ReloadPressed => _ReloadInput.action.WasPressedThisFrame();
    public bool attackHeld => _attackInput.action.IsPressed();
    public bool SecondaryHeld => _SecondaryInput.action.IsPressed();
    public bool InteractPressed => _InteractInput.action.WasPressedThisFrame();
    public bool dashPressed => _dashInput.action.WasPressedThisFrame();
    public bool SprintPressed => _SprintInput.action.WasPressedThisFrame();
    public bool SprintHeld => _SprintInput.action.IsPressed();

}