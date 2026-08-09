using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000234 RID: 564
	[UpdateInGroup(typeof(GameTransitionsCreateGroup))]
	public class ManageStatus : RestaurantSystem
	{
		// Token: 0x060006CC RID: 1740 RVA: 0x00021BF8 File Offset: 0x0001FDF8
		protected override void OnUpdate()
		{
			if (!base.HasSingleton<SKitchenStatus>())
			{
				base.EntityManager.CreateEntity(new ComponentType[] { typeof(SKitchenStatus) });
				this._SingletonEntityQuery_SKitchenStatus_56.SetSingleton<SKitchenStatus>(new SKitchenStatus
				{
					RemainingLives = 1,
					TotalLives = 1
				});
			}
			if (!base.HasSingleton<SMoney>())
			{
				base.EntityManager.CreateEntity(new ComponentType[] { typeof(SMoney) });
			}
		}

		// Token: 0x060006CE RID: 1742 RVA: 0x00021CCF File Offset: 0x0001FECF
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this._SingletonEntityQuery_SKitchenStatus_56 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadWrite<SKitchenStatus>() });
		}

		// Token: 0x04000564 RID: 1380
		private EntityQuery _SingletonEntityQuery_SKitchenStatus_56;
	}
}
