using UnityEngine;
using Quantum;

public class AnimationView : QuantumEntityViewComponent<CustomViewContext>
{
	private Animator _anim;
	private bool _wasGrounded;

	public override void OnInitialize()
	{
		_anim = GetComponentInChildren<Animator>();
	}

	public override void OnActivate(Frame frame)
	{
		
	}

	public override void OnUpdateView()
	{
		var kcc = PredictedFrame.Get<CharacterController3D>(EntityRef);

		bool hasJumped = false;
		if (kcc.Grounded == false && _wasGrounded == true)
		{
			hasJumped = true;
		}
		_wasGrounded = kcc.Grounded;

		var speed = kcc.Velocity.Magnitude.AsFloat;
		if (hasJumped == true)
		{
			_anim.SetTrigger("Jump");
		}
		else if (speed > 0f && kcc.Grounded)
		{
			_anim.SetFloat("Speed", kcc.Velocity.Magnitude.AsFloat);
		}
		else
		{
			_anim.SetFloat("Speed", 0f);
		}
	}
}
