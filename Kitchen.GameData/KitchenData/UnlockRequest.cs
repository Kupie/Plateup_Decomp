using System;

namespace KitchenData
{
	// Token: 0x020000CD RID: 205
	[Serializable]
	public struct UnlockRequest
	{
		// Token: 0x06000227 RID: 551 RVA: 0x00009DDD File Offset: 0x00007FDD
		public UnlockRequest(int day, int tier)
		{
			this.Day = day;
			this.Tier = tier;
		}

		// Token: 0x040003F2 RID: 1010
		public readonly int Day;

		// Token: 0x040003F3 RID: 1011
		public readonly int Tier;
	}
}
