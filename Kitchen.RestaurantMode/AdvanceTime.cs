using System;
using Unity.Collections;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x0200001C RID: 28
	[UpdateInGroup(typeof(TimeManagementGroup))]
	public class AdvanceTime : RestaurantSystem
	{
		// Token: 0x06000045 RID: 69 RVA: 0x00003BF1 File Offset: 0x00001DF1
		protected override void Initialise()
		{
			base.Initialise();
			this.CustomerGroups = base.GetEntityQuery(new ComponentType[] { typeof(CCustomerGroup) });
		}

		// Token: 0x06000046 RID: 70 RVA: 0x00003C24 File Offset: 0x00001E24
		protected override void OnUpdate()
		{
			base.EntityManager.DestroyEntity(base.GetEntityQuery(new ComponentType[] { typeof(SIsRestartedDay) }));
			base.EntityManager.DestroyEntity(base.GetEntityQuery(new ComponentType[] { typeof(SIsNightFirstUpdate) }));
			base.EntityManager.DestroyEntity(base.GetEntityQuery(new ComponentType[] { typeof(SIsDayFirstUpdate) }));
			if (base.Has<SGameOver>())
			{
				return;
			}
			if (base.Has<SPracticeMode>())
			{
				return;
			}
			STime stime = this._SingletonEntityQuery_STime_1.GetSingleton<STime>();
			float dayLength = stime.DayLength;
			if (!stime.ForcePause && base.Has<SIsDayTime>())
			{
				stime.TimeOfDayUnbounded += base.Time.DeltaTime / dayLength;
				stime.SecondsSinceDayBegan += base.Time.DeltaTime;
			}
			stime.TimeOfDay = Mathf.Clamp01(stime.TimeOfDayUnbounded);
			if ((stime.TimeOfDayUnbounded >= 1f && this.CustomerGroups.IsEmpty) || (base.Has<SIsDebugSpeedrun>() && base.Has<SIsDayTime>()))
			{
				stime = new STime
				{
					DayLength = dayLength
				};
				this.BecomeNight();
			}
			this._SingletonEntityQuery_STime_2.SetSingleton<STime>(stime);
		}

		// Token: 0x06000047 RID: 71 RVA: 0x00003E24 File Offset: 0x00002024
		protected void BecomeNight()
		{
			base.EntityManager.CreateEntity(new ComponentType[] { typeof(SIsNightFirstUpdate) });
			if (!base.HasSingleton<SIsNightTime>())
			{
				base.EntityManager.CreateEntity(new ComponentType[] { typeof(SIsNightTime) });
			}
			if (base.HasSingleton<SIsDayTime>())
			{
				base.EntityManager.RemoveComponent<SIsDayTime>(this._SingletonEntityQuery_SIsDayTime_3.GetSingletonEntity());
			}
		}

		// Token: 0x06000049 RID: 73 RVA: 0x00003EE8 File Offset: 0x000020E8
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this._SingletonEntityQuery_STime_1 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadOnly<STime>() });
			this._SingletonEntityQuery_STime_2 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadWrite<STime>() });
			this._SingletonEntityQuery_SIsDayTime_3 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadOnly<SIsDayTime>() });
		}

		// Token: 0x04000031 RID: 49
		private EntityQuery CustomerGroups;

		// Token: 0x04000032 RID: 50
		[ReadOnly]
		private EntityQuery _SingletonEntityQuery_STime_1;

		// Token: 0x04000033 RID: 51
		private EntityQuery _SingletonEntityQuery_STime_2;

		// Token: 0x04000034 RID: 52
		[ReadOnly]
		private EntityQuery _SingletonEntityQuery_SIsDayTime_3;
	}
}
