using System;
using KitchenData;
using Unity.Collections;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020006A8 RID: 1704
	[UpdateInGroup(typeof(GameTransitionsCreateGroup))]
	public class ManageTime : GameSystemBase
	{
		// Token: 0x06001351 RID: 4945 RVA: 0x000531B0 File Offset: 0x000513B0
		protected override void OnUpdate()
		{
			if (!base.HasSingleton<STime>())
			{
				base.EntityManager.CreateEntity(new ComponentType[] { typeof(STime) });
				this._SingletonEntityQuery_STime_20.SetSingleton<STime>(new STime
				{
					DayLength = ProgressionHelpers.GetDayLength(0)
				});
			}
			if (!base.HasSingleton<SDay>())
			{
				base.EntityManager.CreateEntity(new ComponentType[] { typeof(SDay) });
			}
			if (this._SingletonEntityQuery_SDay_21.GetSingleton<SDay>().Day == 0 && base.HasStatus(RestaurantStatus.StartWithDay4))
			{
				this._SingletonEntityQuery_SDay_22.SetSingleton<SDay>(new SDay
				{
					Day = 3
				});
			}
		}

		// Token: 0x06001353 RID: 4947 RVA: 0x000532D4 File Offset: 0x000514D4
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this._SingletonEntityQuery_STime_20 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadWrite<STime>() });
			this._SingletonEntityQuery_SDay_21 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadOnly<SDay>() });
			this._SingletonEntityQuery_SDay_22 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadWrite<SDay>() });
		}

		// Token: 0x0400131A RID: 4890
		private EntityQuery _SingletonEntityQuery_STime_20;

		// Token: 0x0400131B RID: 4891
		[ReadOnly]
		private EntityQuery _SingletonEntityQuery_SDay_21;

		// Token: 0x0400131C RID: 4892
		private EntityQuery _SingletonEntityQuery_SDay_22;
	}
}
