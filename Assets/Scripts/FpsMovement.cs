using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class FpsMovement : MonoBehaviour
{
    [Header("Speed")]
    [SerializeField] private float walkSpeed = 5f;
    [SerializeField] private float runSpeed = 8f;
    [SerializeField] private float crouchSpeed = 5f;

    [Header("Stamina")]
    [SerializeField] private float maxStamina = 5f;           
    [SerializeField] private float staminaDrainRate = 1f;    
    [SerializeField] private float staminaRegenRate = 0.75f;     
    [SerializeField] private float regenDelay = 1f;           
    [SerializeField] private float minStaminaToSprint = 1.5f; 

    [Header("Jump and Fall")]
    [SerializeField] private float jumpForce = 7f;
    [SerializeField] private float gravity = -12f;
    // the -2 below prevents weird jumps when going donw the stairs
    [SerializeField] private float initialFallVelocity = -2f;

    [Header("Crouching")]
    [SerializeField] private float standingHeight = 2f;
    [SerializeField] private float crouchingHeight = 1f;
    [SerializeField] private float crouchTransitionSpeed = 10f;
    [SerializeField] private float cameraOffset = 0.4f;


    [Header("References")]
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private InputActionReference moveAction;
    [SerializeField] private InputActionReference jumpAction;
    [SerializeField] private InputActionReference crouchAction;
    [SerializeField] private InputActionReference sprintAction;

    private CharacterController _characterController;
    private Vector2 _moveInput;
    private bool _isGrounded;
    private bool _isRunning;
    private bool _isCrouching;
    public bool IsCrouching => _isCrouching;
    private float _verticalVelocity;
    private float _targetHeight;
    private float _stamina;
    private float _regenTimer;
    private bool _exhausted;
    private bool _wantsToRun;
    public bool IsRunning => _isRunning;

    private void Awake(){
        _characterController = GetComponent<CharacterController>();
        _targetHeight = standingHeight;
        _stamina = maxStamina;
    }

    private void Start(){
        HUDManager.Instance?.SetStamina(_stamina, maxStamina);
    }

    private void OnEnable(){
        moveAction.action.performed += StoreMovementInput;
        moveAction.action.canceled += StoreMovementInput;
        jumpAction.action.performed += Jump;
        sprintAction.action.performed += Sprint;
        sprintAction.action.canceled += Sprint;
        crouchAction.action.performed += Crouch;

    }

    private void OnDisable(){
        moveAction.action.performed -= StoreMovementInput;
        moveAction.action.canceled -= StoreMovementInput;
        jumpAction.action.performed -= Jump;    // should b negative
        sprintAction.action.performed -= Sprint;
        sprintAction.action.canceled -= Sprint;
        crouchAction.action.performed -= Crouch;
    }

    private void Crouch(InputAction.CallbackContext context){
        if (_isCrouching){
            if (!CanStandUp()){

            }
            _targetHeight = standingHeight;
        } else {
            _targetHeight = crouchingHeight;
        }
        _isCrouching = !_isCrouching;
    }

    private void Sprint(InputAction.CallbackContext context){
        _wantsToRun = context.performed;
    }

    private bool CanStandUp(){
        return !Physics.CapsuleCast(
        transform.position + _characterController.center,
        transform.position + (Vector3.up * _characterController.height / 2),
        _characterController.radius,
        Vector3.up
        );
    }


    private void StoreMovementInput(InputAction.CallbackContext context){
        _moveInput = context.ReadValue<Vector2>();
    }

    private void Update(){
        
        _isGrounded = _characterController.isGrounded;
        HandleGravity();
        HandleStamina();
        HandleMovement();
        HandleCrouchTransition();

        /*if (Input.anyKeyDown){
            foreach ( KeyCode keyCode in System.Enum.GetValues(typeof(KeyCode)))
            {
                if (Input.GetKeyDown(keyCode)){
                    Debug.Log("Key pressed: " + keyCode);
                }
            }
        }*/
    }

    private void Jump (InputAction.CallbackContext context){
        if (_isGrounded) {
            _verticalVelocity = jumpForce;
            GetComponent<Animator>().SetTrigger("doJump");
        }
    }

    private void HandleGravity(){
        if (_isGrounded && _verticalVelocity < 0){
            _verticalVelocity = initialFallVelocity;
        }

        _verticalVelocity += gravity * Time.deltaTime;
    }

    private void HandleMovement(){
        var move = cameraTransform.TransformDirection(new Vector3(_moveInput.x, 0, _moveInput.y)).normalized;
        var currentSpeed = _isCrouching ? crouchSpeed : _isRunning ? runSpeed : walkSpeed;
        var finalMove = move * currentSpeed;
        finalMove.y = _verticalVelocity;


        var collisions = _characterController.Move(finalMove * Time.deltaTime);
        if ((collisions & CollisionFlags.Above) != 0){
            _verticalVelocity = initialFallVelocity;
        }
    }

    private void HandleCrouchTransition(){
        var currentHeight = _characterController.height;
        if (Mathf.Abs(currentHeight - _targetHeight) < 0.01f){
            _characterController.height = _targetHeight;
            return; // Good height
        }


        var newHeight = Mathf.Lerp(currentHeight, _targetHeight, crouchTransitionSpeed * Time.deltaTime);
        _characterController.height = newHeight;
        _characterController.center = Vector3.up * (newHeight * 0.5f);


        var cameraTargetPosition = cameraTransform.localPosition;
        cameraTargetPosition.y = _targetHeight - cameraOffset;
        cameraTransform.localPosition = Vector3.Lerp(
            cameraTransform.localPosition,
            cameraTargetPosition,
            crouchTransitionSpeed * Time.deltaTime);
        
    }

    private void HandleStamina(){
        bool isMoving = _moveInput.sqrMagnitude > 0.01f;
        _isRunning = _wantsToRun && isMoving && !_isCrouching && !_exhausted;

        if (_isRunning){
            _stamina -= staminaDrainRate * Time.deltaTime;
            _regenTimer = regenDelay;

            if (_stamina <= 0f){
                _stamina = 0f;
                _exhausted = true;
                _isRunning = false;
                HUDManager.Instance?.ShowTipOnce("out_of_breath", "You're out of breath!");
            }
        }
        else {
            if (_regenTimer > 0f)
                _regenTimer -= Time.deltaTime;
            else
                _stamina = Mathf.Min(maxStamina, _stamina + staminaRegenRate * Time.deltaTime);

            if (_exhausted && _stamina >= minStaminaToSprint)
                _exhausted = false;
        }

        HUDManager.Instance?.SetStamina(_stamina, maxStamina);
    }
}