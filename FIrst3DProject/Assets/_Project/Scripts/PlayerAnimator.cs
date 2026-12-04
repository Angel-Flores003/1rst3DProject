/*using Unity.VisualScripting;
using UnityEngine;

public class PlayerAnimator : MonoBehaviour
{
	[SerializeField] PlayerMovement movement;
	[SerializeField] PlayerDeath death;
	[SerializeField] private Animator animator;

	[SerializeField] private float speedSmoothTime;

	private void OnEnable()
	{
		movement.JumpStarted += OnJumpStarted;
		death.Died += OnDied;
	}
	private void Update()
	{  // el que canvia tota l’estona
		animator.SetFloat("Speed", movement.CurrentSpeed, speedSmoothTime, Time.deltaTime);
		animator.SetFloat("VerticalVelocity", movement.VerticalVelocity);
		animator.SetBool("IsGrounded", movement.IsGrounded);
		animator.SetBool("IsCrouching", movement.IsCrouching);
	}
	private void OnJumpStarted() { animator.SetTrigger("Jump"); }  // el que passa un cop
	private void OnDied() { animator.SetTrigger("Die"); }

}
*/