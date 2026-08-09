using System;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020001F0 RID: 496
	public abstract class RestaurantSystem : GameSystemBase
	{
		// Token: 0x060005EF RID: 1519 RVA: 0x0001DB9C File Offset: 0x0001BD9C
		protected override void Initialise()
		{
			base.Initialise();
			base.RequireSingletonForUpdate<SKitchenMarker>();
			this.DefaultArchetype = base.EntityManager.CreateArchetype(Array.Empty<ComponentType>());
		}

		// Token: 0x060005F0 RID: 1520 RVA: 0x0001DBD0 File Offset: 0x0001BDD0
		protected FixedSeedContext Seed(int category_seed, int instance)
		{
			if (!Preferences.Get<bool>(Pref.SeedsAffectEverything) && !base.Has<CSpeedrun>())
			{
				return default(FixedSeedContext);
			}
			SFixedSeed sfixedSeed;
			if (base.Require<SFixedSeed>(out sfixedSeed) && sfixedSeed.Seed.IsSet)
			{
				return new FixedSeedContext(sfixedSeed.Seed, category_seed * 1231231 + instance);
			}
			return default(FixedSeedContext);
		}

		// Token: 0x060005F1 RID: 1521 RVA: 0x0001DC34 File Offset: 0x0001BE34
		protected global::UnityEngine.Random.State GetState(int category_seed, int instance)
		{
			if (!Preferences.Get<bool>(Pref.SeedsAffectEverything) && !base.Has<CSpeedrun>())
			{
				return global::UnityEngine.Random.state;
			}
			SFixedSeed sfixedSeed;
			if (base.Require<SFixedSeed>(out sfixedSeed) && sfixedSeed.Seed.IsSet)
			{
				using (new FixedSeedContext(sfixedSeed.Seed, category_seed * 1231231 + instance))
				{
					return global::UnityEngine.Random.state;
				}
			}
			return global::UnityEngine.Random.state;
		}

		// Token: 0x060005F3 RID: 1523 RVA: 0x00006578 File Offset: 0x00004778
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
