using System;
using Unity.Collections;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020000EB RID: 235
	public class HandleLifeLoseEvent : RestaurantSystem
	{
		// Token: 0x06000320 RID: 800 RVA: 0x0000DD83 File Offset: 0x0000BF83
		protected override void Initialise()
		{
			base.Initialise();
			this.Query = base.GetEntityQuery(new ComponentType[] { typeof(CLoseLifeEvent) });
		}

		// Token: 0x06000321 RID: 801 RVA: 0x0000DDB4 File Offset: 0x0000BFB4
		protected override void OnUpdate()
		{
			int num = this.Query.CalculateEntityCount();
			base.EntityManager.DestroyEntity(this.Query);
			if (base.Has<SCheatNoLosing>())
			{
				return;
			}
			if (num > 0)
			{
				SKitchenStatus singleton = this._SingletonEntityQuery_SKitchenStatus_24.GetSingleton<SKitchenStatus>();
				singleton.RemainingLives -= num;
				this._SingletonEntityQuery_SKitchenStatus_25.SetSingleton<SKitchenStatus>(singleton);
			}
		}

		// Token: 0x06000323 RID: 803 RVA: 0x0000DE44 File Offset: 0x0000C044
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this._SingletonEntityQuery_SKitchenStatus_24 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadOnly<SKitchenStatus>() });
			this._SingletonEntityQuery_SKitchenStatus_25 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadWrite<SKitchenStatus>() });
		}

		// Token: 0x04000212 RID: 530
		private EntityQuery Query;

		// Token: 0x04000213 RID: 531
		[ReadOnly]
		private EntityQuery _SingletonEntityQuery_SKitchenStatus_24;

		// Token: 0x04000214 RID: 532
		private EntityQuery _SingletonEntityQuery_SKitchenStatus_25;
	}
}
