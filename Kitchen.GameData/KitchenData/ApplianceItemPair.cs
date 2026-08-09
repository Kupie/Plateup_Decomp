using System;

namespace KitchenData
{
	// Token: 0x02000026 RID: 38
	public readonly struct ApplianceItemPair : IEquatable<ApplianceItemPair>
	{
		// Token: 0x0600004B RID: 75 RVA: 0x00003AF8 File Offset: 0x00001CF8
		public ApplianceItemPair(int item, int appliance)
		{
			this.Item = item;
			this.Appliance = appliance;
		}

		// Token: 0x0600004C RID: 76 RVA: 0x00003B08 File Offset: 0x00001D08
		public override bool Equals(object obj)
		{
			if (obj is ApplianceItemPair)
			{
				ApplianceItemPair applianceItemPair = (ApplianceItemPair)obj;
				return this.Equals(applianceItemPair);
			}
			return false;
		}

		// Token: 0x0600004D RID: 77 RVA: 0x00003B2D File Offset: 0x00001D2D
		public bool Equals(ApplianceItemPair other)
		{
			return this.Item == other.Item && this.Appliance == other.Appliance;
		}

		// Token: 0x0600004E RID: 78 RVA: 0x00003B50 File Offset: 0x00001D50
		public override int GetHashCode()
		{
			return (1969993502 * -1521134295 + this.Item.GetHashCode()) * -1521134295 + this.Appliance.GetHashCode();
		}

		// Token: 0x040000FA RID: 250
		public readonly int Item;

		// Token: 0x040000FB RID: 251
		public readonly int Appliance;
	}
}
