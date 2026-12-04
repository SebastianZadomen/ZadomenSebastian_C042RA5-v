using System;
using System.Runtime.CompilerServices;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputHandler : MonoBehaviour, InputSystem_Actions.IPlayerActions
{
    
	public Vector2 MoveInput { get; private set; }
    public bool SprintHeld { get; private set; }
    public event Action JumpPressed;
    public event Action CrounchPressed;
    public event Action DiePressed;
    public event Action InteracPressed;
	public InputAction moveAction;
	public InputAction sprintAction;
	public InputAction jumpAction;
	public InputAction crounchAction;
	public InputAction dieAction;
	public InputAction interactAction;


	public void Awake()
    {
        moveAction = InputSystem.actions.FindAction("Move");
		sprintAction = InputSystem.actions.FindAction("Sprint");
		jumpAction = InputSystem.actions.FindAction("Jump");
		crounchAction = InputSystem.actions.FindAction("Crouch");
		dieAction = InputSystem.actions.FindAction("Die");
		interactAction = InputSystem.actions.FindAction("Interact");

	}
	
	private void OnEnable()
	{
        moveAction.performed += OnMove;
		moveAction.canceled += OnMove;
        sprintAction.performed += OnSprint;
		sprintAction.canceled += OnSprint;
		crounchAction.performed += OnCrouch;
		dieAction.performed += OnDie;
        interactAction.performed += OnInteract;
	}
    private void OnDisable()
    {
		moveAction.performed -= OnMove;
		moveAction.canceled -= OnMove;
		sprintAction.performed -= OnSprint;
		sprintAction.canceled -= OnSprint;
		crounchAction.performed -= OnCrouch;
		dieAction.performed -= OnDie;
		interactAction.performed -= OnInteract;
	}
    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
    }
	public void OnMove(InputAction.CallbackContext context)
	{
        MoveInput = context.ReadValue<Vector2>();
	}
	public void OnJump(InputAction.CallbackContext context)
	{
        JumpPressed?.Invoke();
	}
	public void OnSprint(InputAction.CallbackContext context)
	{
        SprintHeld = context.ReadValueAsButton();
	}
	public void OnCrouch(InputAction.CallbackContext context)
	{
		CrounchPressed?.Invoke();   
    }
    public void OnDie(InputAction.CallbackContext context)
    {
        DiePressed?.Invoke();
    }
	public void OnInteract(InputAction.CallbackContext context)
	{
		InteracPressed?.Invoke();
	}
}
