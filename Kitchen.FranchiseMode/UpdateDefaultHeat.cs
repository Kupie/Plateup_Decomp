using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020000EA RID: 234
	[UpdateAfter(typeof(RequestKitchenUpdates))]
	[UpdateBefore(typeof(RebuildKitchen))]
	public class UpdateDefaultHeat : FranchiseSystem
	{
		// Token: 0x0600028B RID: 651 RVA: 0x0000FFCC File Offset: 0x0000E1CC
		protected override void Initialise()
		{
			base.Initialise();
			this.HeatSelectors = base.GetEntityQuery(new ComponentType[] { typeof(SHeatSelector) });
			this.RebuildRequests = base.GetEntityQuery(new ComponentType[] { typeof(RebuildKitchen.CRebuildKitchen) });
			base.RequireForUpdate(this.RebuildRequests);
		}

		// Token: 0x0600028C RID: 652 RVA: 0x0001003C File Offset: 0x0000E23C
		protected override void OnUpdate()
		{
			int new_dish = base.GetOrDefault<SPrimaryDish>().Dish;
			int heat = ((new_dish != 0) ? Preferences.Get<PerDishPreference.PerDishRecord>(Pref.DishLastHeat).ValueForDish(new_dish) : 0);
			this.HeatSelectors.RunForEach(delegate(Entity e, SHeatSelector hs)
			{
				if (hs.Dish != new_dish)
				{
					hs.Current = heat;
					this.Set<SHeatSelector>(e, hs);
				}
			});
		}

		// Token: 0x0600028E RID: 654 RVA: 0x000038FB File Offset: 0x00001AFB
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x04000268 RID: 616
		private EntityQuery RebuildRequests;

		// Token: 0x04000269 RID: 617
		private EntityQuery HeatSelectors;
	}
}
