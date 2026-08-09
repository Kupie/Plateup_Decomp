using System;
using System.Collections.Generic;

namespace KitchenData.Workshop
{
	// Token: 0x02000108 RID: 264
	public interface IWorkshopGroupCondition : IWorkshopCondition
	{
		// Token: 0x060002DC RID: 732
		bool Matches(List<Appliance> apps);
	}
}
