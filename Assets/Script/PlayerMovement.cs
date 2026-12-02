using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [Header("References")]
    [SerializeField] InputController _inputController;
    [SerializeField] Camera _mainCamera;
    [SerializeField] GameObject _playerModel;
    [SerializeField] Rigidbody _playerRigidbody;
    [SerializeField] Collider _playerCollider;
    
    [Header("Values")]
    [SerializeField] float _speed;
    [SerializeField] float _SprintSpeed;
    [SerializeField] float _jumpForce;
    [SerializeField] private float _SlamForce;
    [SerializeField] float _slamForceDuration = 2f;
    [SerializeField] float _dashForce;
    [SerializeField] float _dashDuration;
    [SerializeField] float _dashCooldown;
    [SerializeField] LayerMask _groundLayers = ~0;
    [SerializeField] float _groundCheckMargin = 0.1f;
    [SerializeField] float MouseSensitivity = 100f;

    [Header("CameraMovements")]
    [SerializeField] float _maxCameraX;
    [SerializeField] float _maxCameraY;
    
    
    private float _xRotation;
    private bool _isDashing;
    
    bool _isGrounded;
    bool _canDash = true;
    private bool _isSprinting = false;
    private bool ForceMove = false;
    private float StoredForce = 0;
    private Coroutine _storedForceRoutine;
    
    public float Speed
    {
        get => _speed;
        set => _speed = value;
    }
    public bool MoveForced
    {
        get => ForceMove;
        set => ForceMove = value;
    }

    void Start()
    {
        _mainCamera = Camera.main;
        _canDash = true;
        
        LockCursor(true);
    }
    
    public void LockCursor(bool locked)
    {
        if (locked)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
        else
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }
    
     void Update()
     {
         
        _isGrounded = CheckGrounded();

        Vector3 camForward = Vector3.ProjectOnPlane(_mainCamera.transform.forward, Vector3.up).normalized;
        Vector3 camRight = Vector3.ProjectOnPlane(_mainCamera.transform.right, Vector3.up).normalized;

        Vector2 moveDirection = _inputController.moveDirection;
        if (ForceMove) moveDirection.y = 1;
        
        Vector3 LookDirection = _inputController.lookDirection * (MouseSensitivity * Time.deltaTime);
        _xRotation -= LookDirection.y;
        _xRotation = Mathf.Clamp(_xRotation, -_maxCameraX, _maxCameraX);
        _mainCamera.transform.localRotation = Quaternion.Euler(_xRotation, 0, 0);
        transform.root.Rotate(Vector3.up * LookDirection.x);
        Vector3 directionFinale = camRight * moveDirection.x + camForward * moveDirection.y;
        CheckInputs(directionFinale);
        
        Quaternion aimRotation = Quaternion.LookRotation(camForward, Vector3.up);

        if (!_isSprinting) transform.root.Translate(directionFinale * (_speed * Time.deltaTime),Space.World);
        else  transform.root.Translate(directionFinale * (_SprintSpeed * Time.deltaTime),Space.World);
    }
     
     public void CheckInputs(Vector3 directionFinale)
     {
         CheckForSprint();
         CheckForDash(directionFinale);
         CheckForJump();
         CheckForSlam();
    }

     public void CheckForSprint()
     {
         _isSprinting = _inputController.SprintHeld;
     }
     
    #region Movement
    void CheckForJump()
    {
        if (_inputController.jumpPressed && _isGrounded)
        {
            _playerRigidbody.AddForce(Vector3.up * (_jumpForce + StoredForce), ForceMode.Impulse);

            if (_storedForceRoutine != null)
            {
                StopCoroutine(_storedForceRoutine);
                _storedForceRoutine = null;
            }
            StoredForce = 0f;
        }
    }
    
    void CheckForSlam()
    {
        if (_inputController.CrouchPressed && !_isGrounded)
        {
            _playerRigidbody.AddForce(Vector3.down * _SlamForce, ForceMode.Impulse);

            // Un IEnumerator doit être lancé avec StartCoroutine, sinon son code ne s'exécute jamais.
            // On arrête l'ancienne routine pour ne pas que son timer remette StoredForce à 0 trop tôt.
            if (_storedForceRoutine != null) StopCoroutine(_storedForceRoutine);
            _storedForceRoutine = StartCoroutine(KeepSlamForce());
        }
    }

    bool CheckGrounded()
    {
        if (_playerCollider == null)
        {
            return false;
        }

        Bounds bounds = _playerCollider.bounds;
        return Physics.Raycast(
            bounds.center,
            Vector3.down,
            bounds.extents.y + _groundCheckMargin,
            _groundLayers, 
            QueryTriggerInteraction.Ignore);
    }

    void CheckForDash(Vector3 finalDirection)
    {
        if (_inputController.dashPressed && _canDash)
        {
            if (finalDirection == Vector3.zero)
            {
                finalDirection = Vector3.ProjectOnPlane(_mainCamera.transform.forward, Vector3.up).normalized;
            }
            
            StartCoroutine(Dash(finalDirection));
            StartCoroutine(DashCooldownRoutine());
        }
    }

    private IEnumerator KeepSlamForce()
    {
        StoredForce = _SlamForce;
        yield return new WaitForSeconds(_slamForceDuration);
        StoredForce = 0f;
        _storedForceRoutine = null;
    }

    private IEnumerator Dash(Vector3  finalDirection)
    {
        _isDashing = true;
        bool HadGravity = _playerRigidbody.useGravity;
        _playerRigidbody.useGravity = false;
        
        float elaspedTime = 0;
        while (elaspedTime < _dashDuration)
        {
            _playerRigidbody.linearVelocity = finalDirection * _dashForce;
            elaspedTime += Time.deltaTime;
            yield return null;
        }

        _playerRigidbody.linearVelocity = Vector3.zero;
        _playerRigidbody.useGravity = HadGravity;

        _isDashing = false;
    }
    
    IEnumerator DashCooldownRoutine()
    {
        _canDash = false;
        Debug.Log("Cooldown...");
        yield return new WaitForSeconds(_dashCooldown);
        _canDash = true;
    }
    #endregion
}