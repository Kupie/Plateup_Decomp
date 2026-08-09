using System;
using System.Collections.Generic;

namespace KitchenData
{
	// Token: 0x020000F3 RID: 243
	public class Upgrade : IWorkshopProduct
	{
		// Token: 0x06000288 RID: 648 RVA: 0x0000ADDC File Offset: 0x00008FDC
		public bool GetResult(List<Appliance> inputs, out Appliance result)
		{
			result = null;
			foreach (Appliance appliance in inputs)
			{
				if (appliance.HasUpgrades)
				{
					result = appliance.Upgrades.Random<Appliance>();
				}
			}
			return result != null;
		}
	}
}
