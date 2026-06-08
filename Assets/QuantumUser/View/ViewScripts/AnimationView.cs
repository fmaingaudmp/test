using UnityEngine;
using Quantum;

public class AnimationView : QuantumEntityViewComponent<CustomViewContext>
{
	private Animator _anim;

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

		var speed = kcc.Velocity.Magnitude.AsFloat;
		if (kcc.Jumped)
		{
			Debug.Log($"{Time.frameCount} JUMPED FLAG IS TRUE ON UPDATE VIEW, TRIG JUMP ANIMATION\n");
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
