using System;
using System.Collections.Generic;
using Sirenix.Utilities;

namespace KitchenData.Workshop
{
	// Token: 0x02000105 RID: 261
	public class MatchTags : IWorkshopGroupCondition, IWorkshopCondition
	{
		// Token: 0x060002D9 RID: 729 RVA: 0x0000BC88 File Offset: 0x00009E88
		public bool Matches(List<Appliance> apps)
		{
			if (apps.IsNullOrEmpty<Appliance>())
			{
				return false;
			}
			ShoppingTags shoppingTags = apps[0].ShoppingTags;
			foreach (Appliance appliance in apps)
			{
				shoppingTags &= appliance.ShoppingTags;
			}
			return this.RequireMismatch != shoppingTags > ShoppingTags.None;
		}

		// Token: 0x040004BD RID: 1213
		public bool RequireMismatch;
	}
}
