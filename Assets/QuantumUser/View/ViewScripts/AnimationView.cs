using UnityEngine;
using Quantum;

public class AnimationView : QuantumEntityViewComponent<CustomViewContext>
{
	private Animator _anim;

	public override void OnInitialize()
	{
		_anim = GetComponentInChildren<Animator>();

		QuantumEvent.Subscribe<EventPlayerJumped>(this, OnPlayerJumped);
	}

	private void OnPlayerJumped(EventPlayerJumped e)
	{
		if (e.Entity == EntityRef)
		{
			Debug.Log($"{Time.frameCount} TRIG JUMP ANIMATION");
			_anim.SetTrigger("Jump");
		}
	}
	public override void OnActivate(Frame frame)
	{
		
	}

	public override void OnUpdateView()
	{
		var kcc = PredictedFrame.Get<CharacterController3D>(EntityRef);

		var speed = kcc.Velocity.Magnitude.AsFloat;
		if (speed > 0f && kcc.Grounded)
		{
			_anim.SetFloat("Speed", kcc.Velocity.Magnitude.AsFloat);
		}
		else
		{
			_anim.SetFloat("Speed", 0f);
		}
	}
}
