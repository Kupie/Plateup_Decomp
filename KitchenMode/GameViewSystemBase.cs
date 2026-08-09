using System;
using KitchenData;

namespace Kitchen
{
	// Token: 0x0200053A RID: 1338
	public abstract class GameViewSystemBase<T> : IncrementalViewSystemBase<T> where T : IViewData, IViewData.ICheckForChanges<T>
	{
		// Token: 0x06000F4F RID: 3919 RVA: 0x00041494 File Offset: 0x0003F694
		protected bool HasStatus(RestaurantStatus status)
		{
			return base.GetOrCreate<SGlobalStatusList>().Has(status);
		}

		// Token: 0x06000F51 RID: 3921 RVA: 0x000414B8 File Offset: 0x0003F6B8
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
