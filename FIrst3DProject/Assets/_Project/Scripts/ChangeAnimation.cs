using UnityEngine;
using UnityEngine.InputSystem;

public class ChangeAnimation : MonoBehaviour
{
    private Animator anim;
	private bool isDancing = false;
	void Start()
	{
		anim = GetComponent<Animator>();
	}


	// Update is called once per frame
	public void OnDance(InputAction.CallbackContext context)
	{
		if (context.started)
		{
			isDancing = !isDancing;
			anim.SetBool("Dance", isDancing);
		}
	}
}