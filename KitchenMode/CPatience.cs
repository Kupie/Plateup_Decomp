using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000378 RID: 888
	public struct CPatience : IComponentData
	{
		// Token: 0x06000A0B RID: 2571 RVA: 0x00028838 File Offset: 0x00026A38
		public CPatience(PatienceReason reason, float time, float total_time = -1f)
		{
			if (total_time < 0f)
			{
				total_time = time;
			}
			this.Active = time > 0f;
			if (this.Active)
			{
				this.StartTime = total_time;
				this.RemainingTime = time;
			}
			else
			{
				this.StartTime = 1f;
				this.RemainingTime = 1f;
			}
			this.Reason = reason;
			this.LastUpdateRate = 0f;
			this.Factors = DisplayedPatienceFactor.None;
		}

		// Token: 0x06000A0C RID: 2572 RVA: 0x000288A5 File Offset: 0x00026AA5
		public CPatience(PatienceReason reason)
		{
			this.Reason = reason;
			this.Active = false;
			this.StartTime = 1f;
			this.RemainingTime = 1f;
			this.LastUpdateRate = 0f;
			this.Factors = DisplayedPatienceFactor.None;
		}

		// Token: 0x06000A0D RID: 2573 RVA: 0x000288DD File Offset: 0x00026ADD
		public void ResetTime()
		{
			this.RemainingTime = this.StartTime;
		}

		// Token: 0x0400095A RID: 2394
		public float StartTime;

		// Token: 0x0400095B RID: 2395
		public float RemainingTime;

		// Token: 0x0400095C RID: 2396
		public bool Active;

		// Token: 0x0400095D RID: 2397
		public PatienceReason Reason;

		// Token: 0x0400095E RID: 2398
		public DisplayedPatienceFactor Factors;

		// Token: 0x0400095F RID: 2399
		public float LastUpdateRate;
	}
}
