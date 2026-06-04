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
		_anim.SetFloat("Speed", kcc.Velocity.Magnitude.AsFloat);
	}
}
