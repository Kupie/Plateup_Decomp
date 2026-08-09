using System;
using Unity.Collections;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000002 RID: 2
	public class DeleteSave : PostgameCleanupSystem
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		protected override void Initialise()
		{
			base.Initialise();
			this.NewsItems = base.GetEntityQuery(new ComponentType[] { typeof(CNewsItem) });
			this.ExpChanges = base.GetEntityQuery(new ComponentType[]
			{
				typeof(CExpChange),
				typeof(CreateEndgameExpReward.SEndgameExpRewarded)
			});
		}

		// Token: 0x06000002 RID: 2 RVA: 0x000020CC File Offset: 0x000002CC
		protected override void OnUpdate()
		{
			if (!base.Has<DeleteSave.SApplyEndOfGameActions>())
			{
				return;
			}
			SEndgameStats sendgameStats;
			bool flag = base.Require<SEndgameStats>(out sendgameStats) && sendgameStats.IsFranchiseCreation;
			if (base.HasSingleton<SSelectedLocation>())
			{
				if (flag)
				{
					base.Set<CSceneChangeData>(this._SingletonEntityQuery_SSelectedLocation_0.GetSingletonEntity());
				}
				else
				{
					int slot = this._SingletonEntityQuery_SSelectedLocation_0.GetSingleton<SSelectedLocation>().Selected.Slot;
					Persistence.FullWorld.Clear(slot);
					base.EntityManager.DestroyEntity(this._SingletonEntityQuery_SSelectedLocation_0.GetSingletonEntity());
				}
			}
			if (!base.HasSingleton<DeleteSave.SGranted>())
			{
				if (!base.HasSingleton<SPlayerLevel>())
				{
					return;
				}
				base.Set<DeleteSave.SGranted>(default(DeleteSave.SGranted));
				using (NativeArray<CExpChange> nativeArray = this.ExpChanges.ToComponentDataArray<CExpChange>(Allocator.Temp))
				{
					SPlayerLevel singleton = this._SingletonEntityQuery_SPlayerLevel_1.GetSingleton<SPlayerLevel>();
					SWaterLevel orDefault = base.GetOrDefault<SWaterLevel>();
					foreach (CExpChange cexpChange in nativeArray)
					{
						orDefault.Increase(cexpChange.ExpGranted / 100);
						(ref singleton).AdvanceByExp(cexpChange.ExpGranted);
					}
					this._SingletonEntityQuery_SPlayerLevel_2.SetSingleton<SPlayerLevel>(singleton);
					this._SingletonEntityQuery_SWaterLevel_3.SetSingleton<SWaterLevel>(orDefault);
					using (NativeArray<CNewsItem> nativeArray2 = this.NewsItems.ToComponentDataArray<CNewsItem>(Allocator.Temp))
					{
						using (NativeArray<Entity> nativeArray3 = this.NewsItems.ToEntityArray(Allocator.Temp))
						{
							for (int i = 0; i < nativeArray2.Length; i++)
							{
								CNewsItem cnewsItem = nativeArray2[i];
								if (cnewsItem.Reward != 0)
								{
									Entity entity = base.EntityManager.CreateEntity();
									base.EntityManager.AddComponentData<CPersistThroughSceneChanges>(entity, default(CPersistThroughSceneChanges));
									base.EntityManager.AddComponentData<CUpgrade>(entity, new CUpgrade
									{
										ID = cnewsItem.Reward,
										IsFromLevel = true
									});
									CPlant cplant;
									if (base.Require<CPlant>(nativeArray3[i], out cplant))
									{
										base.Set<CPlant>(entity, cplant);
										CModifiers cmodifiers;
										if (base.Require<CModifiers>(nativeArray3[i], out cmodifiers))
										{
											base.Set<CModifiers>(entity, cmodifiers);
										}
									}
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x06000004 RID: 4 RVA: 0x00002498 File Offset: 0x00000698
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this._SingletonEntityQuery_SSelectedLocation_0 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadOnly<SSelectedLocation>() });
			this._SingletonEntityQuery_SPlayerLevel_1 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadOnly<SPlayerLevel>() });
			this._SingletonEntityQuery_SPlayerLevel_2 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadWrite<SPlayerLevel>() });
			this._SingletonEntityQuery_SWaterLevel_3 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadWrite<SWaterLevel>() });
		}

		// Token: 0x04000001 RID: 1
		public EntityQuery NewsItems;

		// Token: 0x04000002 RID: 2
		public EntityQuery ExpChanges;

		// Token: 0x04000003 RID: 3
		[ReadOnly]
		private EntityQuery _SingletonEntityQuery_SSelectedLocation_0;

		// Token: 0x04000004 RID: 4
		[ReadOnly]
		private EntityQuery _SingletonEntityQuery_SPlayerLevel_1;

		// Token: 0x04000005 RID: 5
		private EntityQuery _SingletonEntityQuery_SPlayerLevel_2;

		// Token: 0x04000006 RID: 6
		private EntityQuery _SingletonEntityQuery_SWaterLevel_3;

		// Token: 0x02000003 RID: 3
		public struct SGranted : IComponentData
		{
		}

		// Token: 0x02000004 RID: 4
		public struct SApplyEndOfGameActions : IComponentData
		{
		}
	}
}
