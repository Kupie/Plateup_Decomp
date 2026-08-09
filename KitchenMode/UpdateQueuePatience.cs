using System;
using KitchenData;
using Unity.Collections;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x0200044F RID: 1103
	public class UpdateQueuePatience : GameSystemBase
	{
		// Token: 0x06000C30 RID: 3120 RVA: 0x00032FCC File Offset: 0x000311CC
		protected override void Initialise()
		{
			base.Initialise();
			this.Tables = base.GetEntityQuery(new ComponentType[] { typeof(CTableSetModifier) });
			this.Players = base.GetEntityQuery(new ComponentType[] { typeof(CPlayer) });
			this.Boosts = base.GetEntityQuery(new ComponentType[] { typeof(UpdateQueuePatience.CQueuePatienceBoost) });
			this.Queuers = base.GetEntityQuery(new ComponentType[] { typeof(CQueuePosition) });
			this.SPopUps = base.GetEntityQuery(new ComponentType[] { typeof(RestartDayPopup.SPopup) });
		}

		// Token: 0x06000C31 RID: 3121 RVA: 0x000330A8 File Offset: 0x000312A8
		protected override void OnUpdate()
		{
			if (base.Has<SCheatNoPatienceDecrease>())
			{
				return;
			}
			if (base.HasStatus(RestaurantStatus.CannotLose))
			{
				return;
			}
			if (!this.SPopUps.IsEmpty)
			{
				return;
			}
			bool flag = base.HasStatus(RestaurantStatus.NoQueueReset) && base.Has<SIsDayTime>();
			bool flag2 = flag;
			NativeArray<UpdateQueuePatience.CQueuePatienceBoost> nativeArray = this.Boosts.ToComponentDataArray<UpdateQueuePatience.CQueuePatienceBoost>(Allocator.Temp);
			float num = 0f;
			foreach (UpdateQueuePatience.CQueuePatienceBoost cqueuePatienceBoost in nativeArray)
			{
				if (flag2)
				{
					num += cqueuePatienceBoost.Seconds * ((cqueuePatienceBoost.Seconds > 0f) ? 0.5f : 1f);
				}
				else
				{
					num += cqueuePatienceBoost.Seconds;
				}
			}
			nativeArray.Dispose();
			base.EntityManager.DestroyEntity(this.Boosts);
			int num2 = this.Queuers.CalculateEntityCount();
			float num3 = Mathf.Min(5f, Mathf.Pow(1.1f, (float)num2));
			float num4 = DifficultyHelpers.PatiencePlayerCountModifier(this.Players.CalculateEntityCount());
			float num5 = (base.HasStatus(RestaurantStatus.HasQueuePatienceBoost) ? 0.75f : 1f);
			Entity singletonEntity = this._SingletonEntityQuery_SQueueMarker_5.GetSingletonEntity();
			DynamicBuffer<CQueue> buffer = base.GetBuffer<CQueue>(singletonEntity);
			bool flag3 = false;
			Vector3 frontDoor = base.GetFrontDoor(true);
			foreach (CQueue cqueue in buffer)
			{
				CPosition cposition;
				if (base.Require<CPosition>(cqueue.Member, out cposition) && (cposition - frontDoor).Chebyshev() < 3f)
				{
					flag3 = true;
					break;
				}
			}
			Factor factor = 0f;
			DynamicBuffer<CAffectedBy> dynamicBuffer;
			if (base.RequireBuffer<CAffectedBy>(singletonEntity, out dynamicBuffer))
			{
				foreach (CAffectedBy caffectedBy in dynamicBuffer)
				{
					CQueueModifier cqueueModifier;
					if (base.Require<CQueueModifier>(caffectedBy, out cqueueModifier))
					{
						factor += cqueueModifier.PatienceFactor;
					}
				}
			}
			CPatience cpatience = base.GetComponent<CPatience>(singletonEntity);
			if (cpatience.Active)
			{
				if (!flag3 && !flag)
				{
					cpatience = new CPatience(PatienceReason.Queue);
				}
				else
				{
					float num6 = (flag3 ? base.Time.DeltaTime : 0f);
					num6 -= num;
					float num7 = (float)(base.HasSingleton<SWeatherDarkness>() ? 2 : 1);
					float num8 = num7;
					float num9;
					switch (base.GetWeather())
					{
					case WeatherMode.None:
						num9 = 1f;
						break;
					case WeatherMode.Rain:
						num9 = 1.5f;
						break;
					case WeatherMode.Snow:
						num9 = 2f;
						break;
					default:
						num9 = 1f;
						break;
					}
					num7 = num8 * num9;
					num7 *= num5;
					num7 /= GameData.Main.Difficulty.QueuePatienceTime;
					cpatience.RemainingTime -= num6 * num7 * num4 * num3 / factor;
					cpatience.LastUpdateRate = ((num6 > 0f) ? (num7 * num3 / factor) : 0f);
				}
			}
			else if (flag3)
			{
				if (!flag || cpatience.StartTime == 0f)
				{
					cpatience = new CPatience(PatienceReason.Queue)
					{
						Active = true
					};
				}
				else
				{
					cpatience.Active = true;
				}
			}
			if (cpatience.RemainingTime < 0f)
			{
				cpatience = new CPatience(PatienceReason.Queue);
				base.EntityManager.CreateEntity(new ComponentType[] { typeof(CLoseLifeEvent) });
			}
			base.SetComponent<CPatience>(singletonEntity, cpatience);
		}

		// Token: 0x06000C33 RID: 3123 RVA: 0x00033648 File Offset: 0x00031848
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this._SingletonEntityQuery_SQueueMarker_5 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadOnly<SQueueMarker>() });
		}

		// Token: 0x04000B81 RID: 2945
		private EntityQuery Tables;

		// Token: 0x04000B82 RID: 2946
		private EntityQuery Players;

		// Token: 0x04000B83 RID: 2947
		private EntityQuery Boosts;

		// Token: 0x04000B84 RID: 2948
		private EntityQuery Queuers;

		// Token: 0x04000B85 RID: 2949
		private EntityQuery SPopUps;

		// Token: 0x04000B86 RID: 2950
		[ReadOnly]
		private EntityQuery _SingletonEntityQuery_SQueueMarker_5;

		// Token: 0x02000450 RID: 1104
		public struct CQueuePatienceBoost : IComponentData
		{
			// Token: 0x04000B87 RID: 2951
			public float Seconds;
		}
	}
}
