using System;
using System.Collections.Generic;
using Sirenix.Utilities;

namespace KitchenData.Workshop
{
	// Token: 0x0200010E RID: 270
	public class Fixed : IWorkshopProduct
	{
		// Token: 0x060002E7 RID: 743 RVA: 0x0000BD98 File Offset: 0x00009F98
		public bool GetResult(List<Appliance> inputs, out Appliance result)
		{
			result = null;
			if (this.Results.IsNullOrEmpty<Appliance>())
			{
				return false;
			}
			List<Appliance> list = new List<Appliance>(this.Results);
			list.RemoveAll(new Predicate<Appliance>(inputs.Contains));
			if (list.Count == 0)
			{
				return false;
			}
			result = list.Random<Appliance>();
			return true;
		}

		// Token: 0x040004C0 RID: 1216
		public List<Appliance> Results = new List<Appliance>();
	}
}
