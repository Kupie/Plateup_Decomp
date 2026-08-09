using System;
using System.Collections.Generic;
using System.Linq;

namespace KitchenData.Workshop
{
	// Token: 0x02000109 RID: 265
	public class AllConditions : IWorkshopIndividualCondition, IWorkshopCondition
	{
		// Token: 0x060002DD RID: 733 RVA: 0x0000BD08 File Offset: 0x00009F08
		public bool Matches(Appliance app)
		{
			return this.Conditions.All((IWorkshopIndividualCondition c) => c.Matches(app));
		}

		// Token: 0x040004BE RID: 1214
		public List<IWorkshopIndividualCondition> Conditions = new List<IWorkshopIndividualCondition>();
	}
}
