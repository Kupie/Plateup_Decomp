using System;
using System.Collections.Generic;

namespace KitchenData
{
	// Token: 0x020000F4 RID: 244
	public interface IWorkshopProduct
	{
		// Token: 0x0600028A RID: 650
		bool GetResult(List<Appliance> inputs, out Appliance result);
	}
}
