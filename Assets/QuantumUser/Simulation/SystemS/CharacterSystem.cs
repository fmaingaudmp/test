using Photon.Deterministic;

namespace Quantum
{
    public unsafe class CharacterSystem : SystemMainThreadFilter<CharacterSystem.Filter>, ISignalOnComponentAdded<CharacterStats>
    {
		public unsafe void OnAdded(Frame f, EntityRef entity, CharacterStats* component)
		{
            var spec = f.FindAsset(component->Spec);
            component->Power = spec.BasePower;
		}

		public override void Update(Frame f, ref Filter filter)
        {
		}

		public struct Filter
        {
            public EntityRef Entity;
            public CharacterStats* Stats;
        }
    }
}
