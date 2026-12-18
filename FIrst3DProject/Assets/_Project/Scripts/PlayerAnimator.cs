using Unity.VisualScripting;
using UnityEngine;

public class PlayerAnimator : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private PlayerMovement movement;
	//[SerializeField] PlayerDeath death;

	[SerializeField] private float speedSmoothTime = 0.1f;

    private void Update()
    {  // el que canvia tota l’estona
        animator.SetFloat("Speed", movement.CurrentSpeed, speedSmoothTime, Time.deltaTime);
        animator.SetFloat("VerticalVelocity", movement.VerticalVelocity);
        animator.SetBool("IsGrounded", movement.IsGrounded);
        animator.SetBool("IsCrouching", movement.IsCrouching);
    }

    private void OnEnable() { movement.JumpStarted += OnJumpStarted; }
	private void OnDisable() { movement.JumpStarted -= OnJumpStarted; }
    private void OnJumpStarted() { animator.SetTrigger("Jump"); }  // el que passa un cop
	private void OnDied() { animator.SetTrigger("Die"); }
}