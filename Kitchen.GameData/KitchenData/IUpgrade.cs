using System;

namespace KitchenData
{
	// Token: 0x020000F1 RID: 241
	public interface IUpgrade
	{
		// Token: 0x17000094 RID: 148
		// (get) Token: 0x06000280 RID: 640
		int ID { get; }

		// Token: 0x17000095 RID: 149
		// (get) Token: 0x06000281 RID: 641
		int MaximumUpgradeCount { get; }

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x06000282 RID: 642
		string UpgradeName { get; }

		// Token: 0x17000097 RID: 151
		// (get) Token: 0x06000283 RID: 643
		string UpgradeDescription { get; }
	}
}
