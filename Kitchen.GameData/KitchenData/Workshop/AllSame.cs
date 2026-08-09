using System;
using System.Collections.Generic;
using System.Linq;
using Sirenix.Utilities;

namespace KitchenData.Workshop
{
	// Token: 0x02000104 RID: 260
	public class AllSame : IWorkshopGroupCondition, IWorkshopCondition
	{
		// Token: 0x060002D7 RID: 727 RVA: 0x0000BC3C File Offset: 0x00009E3C
		public bool Matches(List<Appliance> apps)
		{
			if (apps.IsNullOrEmpty<Appliance>())
			{
				return false;
			}
			int id = apps[0].ID;
			return apps.All((Appliance app) => app.ID == id);
		}
	}
}
