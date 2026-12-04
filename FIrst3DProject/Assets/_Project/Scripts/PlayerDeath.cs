/*using UnityEngine;
using System;

public class PlayerDeath : MonoBehaviour
{
	[SerializeField] PlayerInputHandler input;
	[SerializeField] PlayerMovement movement;
    
    public bool IsDead { get; private set; }
	
	public event Action Died;

    private void OnEnable() { input.DiePressed += Die; }
	private void OnDisable() { input.DiePressed -= Die; }

	private void Die()
	{
		if (IsDead || !movement.IsGrounded) return;
		IsDead = true;
		movement.enabled = false;
		Died?.Invoke();
	}
}
*/