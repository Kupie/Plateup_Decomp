using System;
using System.Collections.Generic;

namespace KitchenData.Workshop
{
	// Token: 0x0200010B RID: 267
	public class FromList : IWorkshopIndividualCondition, IWorkshopCondition
	{
		// Token: 0x060002E1 RID: 737 RVA: 0x0000BD57 File Offset: 0x00009F57
		public bool Matches(Appliance app)
		{
			return this.Appliances.Contains(app);
		}

		// Token: 0x040004BF RID: 1215
		public List<Appliance> Appliances = new List<Appliance>();
	}
}
