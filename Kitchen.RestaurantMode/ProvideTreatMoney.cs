using System;
using KitchenData;
using Unity.Collections;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000257 RID: 599
	public class ProvideTreatMoney : RestaurantSystem
	{
		// Token: 0x0600072F RID: 1839 RVA: 0x000236C8 File Offset: 0x000218C8
		protected override void OnUpdate()
		{
			if (base.HasSingleton<ProvideTreatMoney.SProvided>())
			{
				return;
			}
			if (base.HasStatus(RestaurantStatus.HalloweenTreatFreeMoney) && base.HasSingleton<SMoney>())
			{
				SMoney singleton = this._SingletonEntityQuery_SMoney_58.GetSingleton<SMoney>();
				this._SingletonEntityQuery_SMoney_59.SetSingleton<SMoney>(new SMoney
				{
					Amount = singleton + 250
				});
				base.World.Add<ProvideTreatMoney.SProvided>();
			}
		}

		// Token: 0x06000731 RID: 1841 RVA: 0x0002375C File Offset: 0x0002195C
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this._SingletonEntityQuery_SMoney_58 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadOnly<SMoney>() });
			this._SingletonEntityQuery_SMoney_59 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadWrite<SMoney>() });
		}

		// Token: 0x040005C1 RID: 1473
		[ReadOnly]
		private EntityQuery _SingletonEntityQuery_SMoney_58;

		// Token: 0x040005C2 RID: 1474
		private EntityQuery _SingletonEntityQuery_SMoney_59;

		// Token: 0x02000258 RID: 600
		private struct SProvided : IComponentData
		{
		}
	}
}
