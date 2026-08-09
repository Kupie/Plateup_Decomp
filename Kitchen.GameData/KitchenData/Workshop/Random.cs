using System;
using System.Collections.Generic;
using System.Linq;
using Sirenix.Utilities;

namespace KitchenData.Workshop
{
	// Token: 0x0200010F RID: 271
	public class Random : IWorkshopProduct
	{
		// Token: 0x060002E9 RID: 745 RVA: 0x0000BE00 File Offset: 0x0000A000
		public bool GetResult(List<Appliance> inputs, out Appliance result)
		{
			result = null;
			if (inputs.IsNullOrEmpty<Appliance>())
			{
				return false;
			}
			ShoppingTags tag = inputs[0].ShoppingTags;
			if (this.MatchTags)
			{
				foreach (Appliance appliance in inputs)
				{
					tag &= appliance.ShoppingTags;
				}
			}
			List<Appliance> list = (from a in GameData.Main.Get<Appliance>()
				where !inputs.Contains(a) && ((!this.MatchTags || (a.ShoppingTags & tag) != ShoppingTags.None) && (!this.RefuseDecorations || !a.ShoppingTags.HasFlag(ShoppingTags.Decoration)) && !a.ShoppingTags.HasFlag(ShoppingTags.SpecialEvent) && !a.SellOnlyAsDuplicate && !a.SellOnlyAsUnique && a.RequiresForShop.IsNullOrEmpty<Appliance>() && a.RequiresProcessForShop.IsNullOrEmpty<Process>()) && (!this.OnlyPurchasable || a.IsPurchasable)
				select a).ToList<Appliance>();
			if (list.Count == 0)
			{
				return false;
			}
			result = list.Random<Appliance>();
			return true;
		}

		// Token: 0x040004C1 RID: 1217
		public bool OnlyPurchasable;

		// Token: 0x040004C2 RID: 1218
		public bool MatchTags;

		// Token: 0x040004C3 RID: 1219
		public bool RefuseDecorations = true;
	}
}
