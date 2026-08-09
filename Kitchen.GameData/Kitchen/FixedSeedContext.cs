using System;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000018 RID: 24
	public struct FixedSeedContext : IDisposable
	{
		// Token: 0x06000020 RID: 32 RVA: 0x00002988 File Offset: 0x00000B88
		public FixedSeedContext(Seed seed, int instance_seed)
		{
			this = new FixedSeedContext(seed.IntValue, instance_seed);
		}

		// Token: 0x06000021 RID: 33 RVA: 0x00002998 File Offset: 0x00000B98
		public FixedSeedContext(int fixed_seed, int instance_seed)
		{
			this.FixedSeed = fixed_seed;
			this.InstanceSeed = instance_seed;
			this.CachedState = global::UnityEngine.Random.state;
			global::UnityEngine.Random.InitState(fixed_seed + 124192293 * instance_seed);
			this.IsInitialised = true;
		}

		// Token: 0x06000022 RID: 34 RVA: 0x000029C8 File Offset: 0x00000BC8
		public FixedSeedContext(global::UnityEngine.Random.State state, int fixed_seed, int instance_seed)
		{
			this.FixedSeed = fixed_seed;
			this.InstanceSeed = instance_seed;
			this.CachedState = global::UnityEngine.Random.state;
			global::UnityEngine.Random.state = state;
			this.IsInitialised = true;
		}

		// Token: 0x06000023 RID: 35 RVA: 0x000029F0 File Offset: 0x00000BF0
		public void Dispose()
		{
			if (this.IsInitialised)
			{
				global::UnityEngine.Random.state = this.CachedState;
			}
		}

		// Token: 0x06000024 RID: 36 RVA: 0x00002A08 File Offset: 0x00000C08
		public FixedSeedContext UseSubcontext(int context_id)
		{
			if (!this.IsInitialised)
			{
				return default(FixedSeedContext);
			}
			return new FixedSeedContext(this.FixedSeed, 124192293 * context_id + this.InstanceSeed);
		}

		// Token: 0x04000035 RID: 53
		private global::UnityEngine.Random.State CachedState;

		// Token: 0x04000036 RID: 54
		private bool IsInitialised;

		// Token: 0x04000037 RID: 55
		private int FixedSeed;

		// Token: 0x04000038 RID: 56
		private int InstanceSeed;
	}
}
