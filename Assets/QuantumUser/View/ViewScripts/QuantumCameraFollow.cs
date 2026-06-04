using UnityEngine;
using Quantum;

public class QuantumCameraFollow : QuantumEntityViewComponent<CustomViewContext>
{
	public Vector3 offset;
	private bool _local;

	public override void OnActivate(Frame frame)
	{
		var link = frame.Get<PlayerLink>(EntityRef);
		_local = Game.PlayerIsLocal(link.Player);
	}

	public override void OnUpdateView()
	{
		if (_local == true)
		{
			ViewContext.MyCamera.transform.position = transform.position + offset;
			ViewContext.MyCamera.transform.LookAt(transform);
		}
	}
}
