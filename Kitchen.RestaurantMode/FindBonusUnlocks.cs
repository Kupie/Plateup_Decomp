using System;
using System.Collections.Generic;
using KitchenData;
using Platforms;
using Unity.Collections;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020001D6 RID: 470
	[UpdateInGroup(typeof(EndOfDayProgressionGroup))]
	[UpdateAfter(typeof(CreateShopRequests))]
	[UpdateBefore(typeof(HandleNewShop))]
	public class FindBonusUnlocks : RestaurantSystem
	{
		// Token: 0x060005BB RID: 1467 RVA: 0x0001C314 File Offset: 0x0001A514
		protected override void Initialise()
		{
			base.Initialise();
			this.AdditionalPacksUnshown = base.GetEntityQuery(new EntityQueryDesc[] { new QueryHelper().All(new ComponentType[] { typeof(CAddUnlockPack) }).None(new ComponentType[]
			{
				typeof(FindBonusUnlocks.CHasShown),
				typeof(FindBonusUnlocks.SIsShowing)
			}) });
			this.AdditionalPacksChosen = base.GetEntityQuery(new EntityQueryDesc[] { new QueryHelper().All(new ComponentType[]
			{
				typeof(CAddUnlockPack),
				typeof(FindBonusUnlocks.CHasShown)
			}) });
			this.CurrentUnlocks = base.GetEntityQuery(new ComponentType[] { typeof(CProgressionUnlock) });
			this.CurrentOptions = base.GetEntityQuery(new ComponentType[] { typeof(CProgressionOption) });
			this.CurrentUnlockIDs = new HashSet<int>();
		}

		// Token: 0x060005BC RID: 1468 RVA: 0x0001C450 File Offset: 0x0001A650
		public override void AfterLoading(SaveSystemType system_type)
		{
			base.AfterLoading(system_type);
			if (Platform.Current.IsPlaytesting)
			{
				using (NativeArray<Entity> allEntities = base.EntityManager.GetAllEntities(Allocator.Temp))
				{
					foreach (Entity entity in allEntities)
					{
						if (base.EntityManager.HasComponent<FindBonusUnlocks.CAddPack>(entity))
						{
							FindBonusUnlocks.CAddPack componentData = base.EntityManager.GetComponentData<FindBonusUnlocks.CAddPack>(entity);
							base.EntityManager.RemoveComponent<FindBonusUnlocks.CAddPack>(entity);
							base.EntityManager.AddComponentData<CAddUnlockPack>(entity, new CAddUnlockPack
							{
								PackID = componentData.PackID
							});
						}
						if (base.EntityManager.GetComponentCount(entity) == 0)
						{
							base.EntityManager.DestroyEntity(entity);
						}
					}
				}
			}
		}

		// Token: 0x060005BD RID: 1469 RVA: 0x0001C558 File Offset: 0x0001A758
		protected override void OnUpdate()
		{
			if (!base.HasSingleton<CUnlockPack>())
			{
				Entity entity = base.Set<CUnlockPack>(new CUnlockPack
				{
					ActiveUnlockPack = AssetReference.DefaultUnlockPack
				});
				base.Set<CAddUnlockPack>(entity, new CAddUnlockPack
				{
					PackID = AssetReference.DefaultUnlockPack
				});
			}
			else
			{
				Entity singletonEntity = this._SingletonEntityQuery_CUnlockPack_49.GetSingletonEntity();
				CUnlockPack component = base.GetComponent<CUnlockPack>(singletonEntity);
				base.Set<CAddUnlockPack>(singletonEntity, new CAddUnlockPack
				{
					PackID = component.ActiveUnlockPack
				});
			}
			if (!base.Has<SIsNightTime>())
			{
				base.EntityManager.RemoveComponent<FindBonusUnlocks.CHasShown>(this.AdditionalPacksChosen);
				Entity entity2;
				if (base.TryGetSingletonEntity<FindBonusUnlocks.SIsShowing>(out entity2))
				{
					base.Unset<FindBonusUnlocks.SIsShowing>(entity2);
				}
				return;
			}
			bool flag = !this.CurrentOptions.IsEmpty;
			int num = 0;
			Entity entity3 = default(Entity);
			CAddUnlockPack caddUnlockPack = default(CAddUnlockPack);
			if (base.Has<FindBonusUnlocks.SIsShowing>())
			{
				entity3 = base.GetEntity<FindBonusUnlocks.SIsShowing>();
				if (base.Has<FindBonusUnlocks.CRequestReroll>())
				{
					base.Clear<FindBonusUnlocks.CRequestReroll>();
					num = base.GetOrDefault<SCardActionDetails>().RerollIndex + 1;
					caddUnlockPack = base.GetOrDefault<CAddUnlockPack>(entity3);
				}
				else
				{
					if (flag)
					{
						return;
					}
					base.Unset<FindBonusUnlocks.SIsShowing>(entity3);
					entity3 = default(Entity);
				}
			}
			if (entity3 == default(Entity))
			{
				if (this.AdditionalPacksUnshown.IsEmpty)
				{
					return;
				}
				entity3 = this.AdditionalPacksUnshown.First(out caddUnlockPack);
			}
			if (entity3 == default(Entity))
			{
				return;
			}
			if (!this.CurrentOptions.IsEmpty)
			{
				return;
			}
			base.Set<FindBonusUnlocks.SIsShowing>(entity3, default(FindBonusUnlocks.SIsShowing));
			base.Set<FindBonusUnlocks.CHasShown>(entity3, default(FindBonusUnlocks.CHasShown));
			int packID = caddUnlockPack.PackID;
			if (packID == 0)
			{
				return;
			}
			int num2 = 1;
			SDay sday;
			if (base.Require<SDay>(out sday))
			{
				num2 = sday.Day;
			}
			using (FixedSeedContext fixedSeedContext = base.Seed(84902921, num2))
			{
				using (NativeArray<CProgressionUnlock> nativeArray = this.CurrentUnlocks.ToComponentDataArray<CProgressionUnlock>(Allocator.Temp))
				{
					this.CurrentUnlockIDs.Clear();
					foreach (CProgressionUnlock cprogressionUnlock in nativeArray)
					{
						this.CurrentUnlockIDs.Add(cprogressionUnlock.ID);
					}
					int num3 = 0;
					Entity singletonEntity2 = this._SingletonEntityQuery_SLayout_50.GetSingletonEntity();
					if (base.HasComponent<CFranchiseTier>(singletonEntity2))
					{
						num3 = base.GetComponent<CFranchiseTier>(singletonEntity2).Tier;
					}
					UnlockPack unlockPack;
					if (!GameData.Main.TryGet<UnlockPack>(packID, out unlockPack, false))
					{
						Debug.LogError(string.Format("Couldn't find UnlockPack with ID {0}", packID));
					}
					else
					{
						using (fixedSeedContext.UseSubcontext(1))
						{
							UnlockOptions options = unlockPack.GetOptions(this.CurrentUnlockIDs, new UnlockRequest(sday.Day, num3), num);
							if (options.Unlock1 != null)
							{
								this.AddOption(options.Unlock1.ID);
							}
							if (options.Unlock2 != null)
							{
								this.AddOption(options.Unlock2.ID);
							}
						}
					}
				}
			}
		}

		// Token: 0x060005BE RID: 1470 RVA: 0x0001CA48 File Offset: 0x0001AC48
		private void AddOption(int id)
		{
			Entity entity = base.EntityManager.CreateEntity(new ComponentType[] { typeof(CProgressionOption) });
			base.EntityManager.SetComponentData<CProgressionOption>(entity, new CProgressionOption
			{
				ID = id
			});
			base.Set<CUnlockSelectPopupType>(entity, new CUnlockSelectPopupType
			{
				RewardType = UnlockRewardType.Standard
			});
		}

		// Token: 0x060005C0 RID: 1472 RVA: 0x0001CAB8 File Offset: 0x0001ACB8
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this._SingletonEntityQuery_CUnlockPack_49 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadOnly<CUnlockPack>() });
			this._SingletonEntityQuery_SLayout_50 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadOnly<SLayout>() });
		}

		// Token: 0x0400046D RID: 1133
		private EntityQuery UnconvertedUnlocks;

		// Token: 0x0400046E RID: 1134
		private EntityQuery AdditionalPacksUnshown;

		// Token: 0x0400046F RID: 1135
		private EntityQuery AdditionalPacksChosen;

		// Token: 0x04000470 RID: 1136
		private EntityQuery CurrentUnlocks;

		// Token: 0x04000471 RID: 1137
		private EntityQuery CurrentOptions;

		// Token: 0x04000472 RID: 1138
		private HashSet<int> CurrentUnlockIDs;

		// Token: 0x04000473 RID: 1139
		[ReadOnly]
		private EntityQuery _SingletonEntityQuery_CUnlockPack_49;

		// Token: 0x04000474 RID: 1140
		[ReadOnly]
		private EntityQuery _SingletonEntityQuery_SLayout_50;

		// Token: 0x020001D7 RID: 471
		public struct CRequestReroll : IComponentData
		{
		}

		// Token: 0x020001D8 RID: 472
		[Obsolete]
		public struct SHasRun : IComponentData
		{
		}

		// Token: 0x020001D9 RID: 473
		[Obsolete]
		public struct CAddPack : IComponentData
		{
			// Token: 0x04000475 RID: 1141
			public int PackID;
		}

		// Token: 0x020001DA RID: 474
		private struct CHasShown : IComponentData
		{
		}

		// Token: 0x020001DB RID: 475
		[Obsolete]
		private struct CHasChosen : IComponentData
		{
		}

		// Token: 0x020001DC RID: 476
		public struct SIsShowing : IComponentData
		{
		}

		// Token: 0x020001DD RID: 477
		private struct SBaseUnlockPack : IComponentData
		{
		}
	}
}
