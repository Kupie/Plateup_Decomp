using System;

namespace Kitchen.NetworkSupport
{
	// Token: 0x02000020 RID: 32
	public interface ILiveness
	{
		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000083 RID: 131
		bool IsLive { get; }

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x06000084 RID: 132
		bool IsGoodQuality { get; }

		// Token: 0x06000085 RID: 133
		void RefreshLiveness();
	}
}
