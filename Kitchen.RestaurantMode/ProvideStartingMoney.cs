using System;
using KitchenData;
using Unity.Collections;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200012D RID: 301
	public class ProvideStartingMoney : RestaurantSystem
	{
		// Token: 0x060003F9 RID: 1017 RVA: 0x000126DC File Offset: 0x000108DC
		protected override void OnUpdate()
		{
			if (base.HasSingleton<ProvideStartingMoney.SProvided>())
			{
				return;
			}
			if (base.HasStatus(RestaurantStatus.FreeMoneyOnStart) && base.HasSingleton<SMoney>())
			{
				SMoney singleton = this._SingletonEntityQuery_SMoney_32.GetSingleton<SMoney>();
				this._SingletonEntityQuery_SMoney_33.SetSingleton<SMoney>(new SMoney
				{
					Amount = singleton + 50
				});
				base.World.Add<ProvideStartingMoney.SProvided>();
			}
		}

		// Token: 0x060003FB RID: 1019 RVA: 0x00012770 File Offset: 0x00010970
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this._SingletonEntityQuery_SMoney_32 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadOnly<SMoney>() });
			this._SingletonEntityQuery_SMoney_33 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadWrite<SMoney>() });
		}

		// Token: 0x040002C6 RID: 710
		[ReadOnly]
		private EntityQuery _SingletonEntityQuery_SMoney_32;

		// Token: 0x040002C7 RID: 711
		private EntityQuery _SingletonEntityQuery_SMoney_33;

		// Token: 0x0200012E RID: 302
		private struct SProvided : IComponentData
		{
		}
	}
}
