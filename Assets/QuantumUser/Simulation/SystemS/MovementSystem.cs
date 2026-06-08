namespace Quantum
{
    using Photon.Deterministic;

	public unsafe class MovementSystem : SystemMainThreadFilter<MovementSystem.Filter>, ISignalOnPlayerAdded
    {
        public override void Update(Frame f, ref Filter filter)
        {
            var input = f.GetPlayerInput(filter.Link->Player);

            var direction = input->Direction;
            if (direction.Magnitude > 1)
            {
                direction = direction.Normalized;
            }

            if (input->Jump.WasPressed)
            {
				UnityEngine.Debug.Log($"{UnityEngine.Time.frameCount} JUMP REQUESTED\n");
				filter.KCC->Jump(f);
                if (filter.KCC->Jumped == true)
                {
					UnityEngine.Debug.Log($"{UnityEngine.Time.frameCount} JUMP FLAG IS TRUE AFTER REQUEST\n");
				}
			}
            else
            {
                filter.KCC->Move(f, filter.Entity, direction.XOY);
            }

			var velocity = filter.KCC->Velocity;
            velocity.Y = 0;
            if (velocity.Magnitude > FP.EN2)
            {
                filter.Transform->Rotation = FPQuaternion.LookRotation(velocity.Normalized);
            }
        }

		public struct Filter
        {
            public EntityRef Entity;
            public Transform3D* Transform;
            public CharacterController3D* KCC;
            public PlayerLink* Link;
        }

		void ISignalOnPlayerAdded.OnPlayerAdded(Frame f, PlayerRef player, bool firstTime)
		{
            var runtimePlayer = f.GetPlayerData(player);
            var entity = f.Create(runtimePlayer.PlayerAvatar);

            var link = new PlayerLink()
            {
                Player = player
            };
            f.Add(entity, link);

			//if (f.Unsafe.TryGetPointer<Transform3D>(entity, out Transform3D* transform))
			if (f.Unsafe.TryGetPointer<Transform3D>(entity, out var transform))
			{
                transform->Position = new FPVector3(player * 2, 2, 0);
            }
		}
	}
}
