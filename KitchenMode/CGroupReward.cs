using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000377 RID: 887
	public struct CGroupReward : IComponentData
	{
		// Token: 0x06000A08 RID: 2568 RVA: 0x00028800 File Offset: 0x00026A00
		public static implicit operator CGroupReward(int t)
		{
			return new CGroupReward
			{
				Amount = t
			};
		}

		// Token: 0x06000A09 RID: 2569 RVA: 0x0002881E File Offset: 0x00026A1E
		public static implicit operator int(CGroupReward h)
		{
			return h.Amount;
		}

		// Token: 0x06000A0A RID: 2570 RVA: 0x00028826 File Offset: 0x00026A26
		public static CGroupReward operator +(CGroupReward a, int b)
		{
			return a + b;
		}

		// Token: 0x04000959 RID: 2393
		public int Amount;
	}
}
