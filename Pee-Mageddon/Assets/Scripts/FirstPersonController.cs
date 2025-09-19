using System;
using _Scripts;
using UnityEngine;
using UnityEngine.InputSystem;

public class FirstPersonController : MonoBehaviour
{

    [Header("References")]
    [SerializeField] InputActionAsset playerControls;
    [SerializeField] Camera playerCamera;
    [SerializeField] GameObject playerModelPissing;
    [SerializeField] GameObject playerModelNotPissing;
    
    [Header("Settings")]
    [SerializeField] float moveSpeed = 2f;
    [SerializeField] float mouseSensitivity = 0.2f;    
    [SerializeField] float sprintSpeed = 3f;
    
    CharacterController _characterController;
    
    InputAction _moveAction;
    InputAction _lookAction;
    InputAction _attackAction;
    InputAction _sprintAction;

    Vector2 _moveInput;
    Vector2 _lookInput;

    GameState _currentGameState = GameState.GameLaunch;
    
    float _verticalRotation;
    bool _energyDrinkTargeted = false;
    GameObject _energyDrinkTarget;

    public static event Action EnergyDrinkDrank;

    
    void Awake()
    {
        _characterController = GetComponent<CharacterController>();
        
        _moveAction = playerControls.FindAction("Move");
        _lookAction = playerControls.FindAction("Look");
        _attackAction = playerControls.FindAction("Attack");
        _sprintAction = playerControls.FindAction("Sprint");
        
    }
    
    void Update()
    {
        if (_currentGameState != GameState.Gameplay) return;
        HandleMovement();
        HandleRotation();
        HandleAttackAction();
    }

    void HandleAttackAction()
    {
        if (!_energyDrinkTargeted || !_energyDrinkTarget || !_attackAction.triggered) return;
        EnergyDrinkDrank?.Invoke();
        Destroy(_energyDrinkTarget);
        _energyDrinkTargeted = false;
        _energyDrinkTarget = null;
    }

    void HandleMovement()
    {
        var speedMultiplier = _sprintAction.ReadValue<float>() > 0 ? sprintSpeed : moveSpeed;
        _moveInput = _moveAction.ReadValue<Vector2>();
        
        var moveDirection = transform.forward * _moveInput.y + transform.right * _moveInput.x;
        _characterController.Move(moveDirection * (speedMultiplier * Time.deltaTime));
    }

    void HandleRotation()
    {
        _lookInput = _lookAction.ReadValue<Vector2>();
        var mouseXRotation = _lookInput.x * mouseSensitivity;
        transform.Rotate(0, mouseXRotation, 0);
        
        _verticalRotation -= _lookInput.y * mouseSensitivity;
        _verticalRotation = Mathf.Clamp(_verticalRotation, -90f, 40f);
        playerCamera.transform.localRotation = Quaternion.Euler(_verticalRotation, 0, 0);
    }

    void OnEnable()
    {
        _moveAction.Enable();
        _lookAction.Enable();
        _attackAction.Enable();
        _sprintAction.Enable();
        GameManager.GameStateChanged += HandleGameStateChange;
        PissHandler.EnergyDrinkTargeted += UpdateEnergyDrinkTarget;
        PissHandler.PissEmptied += HandleModelNotPissingChange;
        PissHandler.PissFilled += HandleModelPissingChange;

    }
    void OnDisable()
    {
        _moveAction.Disable();
        _lookAction.Disable();
        _attackAction.Disable();
        _sprintAction.Disable();
        GameManager.GameStateChanged -= HandleGameStateChange;
        PissHandler.EnergyDrinkTargeted -= UpdateEnergyDrinkTarget;
        PissHandler.PissEmptied -= HandleModelNotPissingChange;
        PissHandler.PissFilled -= HandleModelPissingChange;
    }

    void UpdateEnergyDrinkTarget(bool isTargeting, GameObject target)
    {
        _energyDrinkTargeted = isTargeting;
        _energyDrinkTarget = isTargeting ? target : null;
    }

    void GameStart()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void HandleModelPissingChange()
    {
        playerModelPissing.SetActive(true);
        playerModelNotPissing.SetActive(false);
    }
    
    void HandleModelNotPissingChange()
    {
        playerModelNotPissing.SetActive(true);
        playerModelPissing.SetActive(false);
    }

    void GameplayStart()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void GameOver()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    void HandleGameStateChange(GameState gameState)
    {
        if (_currentGameState == gameState) return;
        
        _currentGameState = gameState;
        switch (gameState)
        {
            case GameState.GameLaunch:
                GameStart();
                break;
            case GameState.Gameplay:
                GameplayStart();
                break;
            case GameState.GameOver:
                GameOver();
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(gameState), gameState, null);
        }
    }
}