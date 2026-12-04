using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputHandler : MonoBehaviour
{
    public Vector2 MoveInput {get; private set;}
    public bool SprintHeld {get; private set;}

	public event Action MovePressed;
	public event Action SprintPressed;
	public event Action JumpPressed;
	public event Action CrouchPressed;
	public event Action DiePressed;


	private InputAction moveAction;
	private InputAction sprintAction;
	private InputAction jumpAction;
	private InputAction crouchAction;
	private InputAction dieAction;
	private InputAction interactAction;

	private void Awake()
    {
		moveAction = InputSystem.actions.FindAction("Move");
		sprintAction = InputSystem.actions.FindAction("Sprint");
		jumpAction = InputSystem.actions.FindAction("Jump");
		crouchAction = InputSystem.actions.FindAction("Crouch");
		dieAction = InputSystem.actions.FindAction("Die");
	}

    private void OnEnable()
    {
		moveAction.performed += OnMove;
		moveAction.canceled += OnMove;
		sprintAction.performed += OnSprint;
		sprintAction.canceled += OnSprint;
		jumpAction.performed += OnJump;
		jumpAction.canceled += OnJump;
		crouchAction.performed += OnCrouch;
		crouchAction.canceled += OnCrouch;
		dieAction.performed += OnDie;
		dieAction.canceled += OnDie;
	}

	private void OnDisable()
    {
		moveAction.performed -= OnMove;
		moveAction.canceled -= OnMove;
		sprintAction.performed -= OnSprint;
		sprintAction.canceled -= OnSprint;
		jumpAction.performed -= OnJump;
		jumpAction.canceled -= OnJump;
		crouchAction.performed -= OnCrouch;
		crouchAction.canceled -= OnCrouch;
		dieAction.performed -= OnDie;
		dieAction.canceled -= OnDie;
	}

	private void OnMove(InputAction.CallbackContext context)
	{
		MoveInput = context.ReadValue<Vector2>();
	}

	private void OnSprint(InputAction.CallbackContext context)
	{
		SprintPressed?.Invoke();
	}
	private void OnJump(InputAction.CallbackContext context)
	{
		JumpPressed?.Invoke();
	}
	private void OnCrouch(InputAction.CallbackContext context)
	{
		CrouchPressed?.Invoke();
	}
	private void OnDie(InputAction.CallbackContext context)
	{
		DiePressed?.Invoke();
	}
}
