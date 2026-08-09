using System;
using KitchenData;
using Unity.Collections;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020000E2 RID: 226
	public class CheckGameOverFromLife : RestaurantSystem
	{
		// Token: 0x060002FA RID: 762 RVA: 0x0000D415 File Offset: 0x0000B615
		protected override void Initialise()
		{
			base.Initialise();
			this.Patience = base.GetEntityQuery(new ComponentType[] { typeof(CPatience) });
		}

		// Token: 0x060002FB RID: 763 RVA: 0x0000D448 File Offset: 0x0000B648
		protected override void OnUpdate()
		{
			SKitchenStatus singleton = this._SingletonEntityQuery_SKitchenStatus_21.GetSingleton<SKitchenStatus>();
			if (!base.HasSingleton<SGameOver>() && singleton.RemainingLives <= 0 && !base.Has<SPracticeMode>() && !this.RescuedByStatus() && !this.RescuedByAppliance() && !this.RescuedByDay())
			{
				Entity entity = base.EntityManager.CreateEntity(new ComponentType[]
				{
					typeof(SGameOver),
					typeof(CGamePauseBlock)
				});
				base.EntityManager.SetComponentData<SGameOver>(entity, new SGameOver
				{
					Reason = LossReason.Patience
				});
			}
		}

		// Token: 0x060002FC RID: 764 RVA: 0x0000D54E File Offset: 0x0000B74E
		private bool RescuedByStatus()
		{
			return base.HasStatus(RestaurantStatus.CannotLose);
		}

		// Token: 0x060002FD RID: 765 RVA: 0x0000D55C File Offset: 0x0000B75C
		private bool RescuedByAppliance()
		{
			SKitchenStatus singleton = this._SingletonEntityQuery_SKitchenStatus_21.GetSingleton<SKitchenStatus>();
			EntityQuery entityQuery = base.GetEntityQuery(new EntityQueryDesc[] { new QueryHelper().All(new ComponentType[] { typeof(CPreventGameOver) }).None(new ComponentType[] { typeof(CPreventGameOverConsumed) }) });
			if (!entityQuery.IsEmpty)
			{
				base.EntityManager.AddComponent<CPreventGameOverConsumed>(entityQuery.First());
				this._SingletonEntityQuery_SKitchenStatus_22.SetSingleton<SKitchenStatus>(new SKitchenStatus
				{
					RemainingLives = 1,
					TotalLives = singleton.TotalLives
				});
				using (NativeArray<Entity> nativeArray = this.Patience.ToEntityArray(Allocator.Temp))
				{
					foreach (Entity entity in nativeArray)
					{
						CPatience cpatience;
						if (base.Require<CPatience>(entity, out cpatience))
						{
							cpatience.ResetTime();
							base.Set<CPatience>(entity, cpatience);
						}
					}
					return true;
				}
				return false;
			}
			return false;
		}

		// Token: 0x060002FE RID: 766 RVA: 0x0000D72C File Offset: 0x0000B92C
		private bool RescuedByDay()
		{
			SKitchenStatus singleton = this._SingletonEntityQuery_SKitchenStatus_21.GetSingleton<SKitchenStatus>();
			if (this._SingletonEntityQuery_SDay_23.GetSingleton<SDay>().Day <= 3)
			{
				base.World.Add(new COfferRestartDay
				{
					Reason = LossReason.Patience
				});
				this._SingletonEntityQuery_SKitchenStatus_22.SetSingleton<SKitchenStatus>(new SKitchenStatus
				{
					RemainingLives = singleton.TotalLives,
					TotalLives = singleton.TotalLives
				});
				return true;
			}
			return false;
		}

		// Token: 0x06000300 RID: 768 RVA: 0x0000D7E0 File Offset: 0x0000B9E0
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this._SingletonEntityQuery_SKitchenStatus_21 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadOnly<SKitchenStatus>() });
			this._SingletonEntityQuery_SKitchenStatus_22 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadWrite<SKitchenStatus>() });
			this._SingletonEntityQuery_SDay_23 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadOnly<SDay>() });
		}

		// Token: 0x040001FB RID: 507
		private EntityQuery Patience;

		// Token: 0x040001FC RID: 508
		[ReadOnly]
		private EntityQuery _SingletonEntityQuery_SKitchenStatus_21;

		// Token: 0x040001FD RID: 509
		private EntityQuery _SingletonEntityQuery_SKitchenStatus_22;

		// Token: 0x040001FE RID: 510
		[ReadOnly]
		private EntityQuery _SingletonEntityQuery_SDay_23;
	}
}
