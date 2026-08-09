using System;
using System.Collections.Generic;
using System.Linq;
using Sirenix.Utilities;

namespace KitchenData.Workshop
{
	// Token: 0x02000103 RID: 259
	public class AllDifferent : IWorkshopGroupCondition, IWorkshopCondition
	{
		// Token: 0x060002D5 RID: 725 RVA: 0x0000BBE4 File Offset: 0x00009DE4
		public bool Matches(List<Appliance> apps)
		{
			if (apps.IsNullOrEmpty<Appliance>())
			{
				return false;
			}
			return new HashSet<int>(apps.Select((Appliance a) => a.ID)).Count == apps.Count;
		}
	}
}
