/*using System;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
	[Header("References")]
	[SerializeField] private PlayerInputHandler input;

    [Header("Settings")]
    [SerializeField] private float walkSpeed = 2f;
    [SerializeField] private float runSpeed = 5f;
	
	public event Action JumpStarted;

	private CharacterController controller;
	private Camera cameraTransform;

	private float targetSpeed;
	private float standingHeight;

	

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        standingHeight = controller.height;
    }

    void Update()
    {
		// Al final de l’Update:
		Vector3 velocity = moveDirection * targetSpeed;
		velocity.y = verticalVelocity;
		controller.Move(velocity * Time.deltaTime);
	}
	private Vector3 GetMoveDirection()
	{
		Vector2 inputValue = input.MoveInput;

		// Només la part horitzontal de la càmera
		Vector3 forward = cameraTransform.forward;
		forward.y = 0f;
		forward.Normalize();
		Vector3 right = cameraTransform.right;
		right.y = 0f;
		right.Normalize();

		Vector3 direction = forward * inputValue.y + right * inputValue.x;
		return Vector3.ClampMagnitude(direction, 1f);
	}

	private void ApplyGravity()
	{
		if (controller.isGrounded && verticalVelocity < 0f)
			verticalVelocity = -2f;

		verticalVelocity += gravity * Time.deltaTime;
	}

	private void OnJumpPressed()
	{  // l’avisa el PlayerInputHandler
		if (!controller.isGrounded || IsCrouching || jumpTimer >= 0f) return;
		jumpTimer = jumpDelay;          // fase 1: comença a preparar-se
		JumpStarted?.Invoke();
	}

	private void UpdateJumpPreparation()
	{  // es crida a cada Update
		if (jumpTimer < 0f) return;

		jumpTimer -= Time.deltaTime;
		
		if (jumpTimer < 0f)             // fase 2: s’enlaira
			verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
	}

	private float GetTargetSpeed()
	{
		if (IsCrouching) return crouchSpeed;

		if (input.SprintHeld) return runSpeed;
		
		return walkSpeed;
	}

	private void OnCrouchPressed()
	{
		if (!controller.isGrounded) return;

		IsCrouching = !IsCrouching;
		
		float newHeight = IsCrouching ? crouchHeight : standingHeight;
		
		controller.height = newHeight;
		controller.center = new Vector3(0f, newHeight / 2f, 0f);
	}

}
*/