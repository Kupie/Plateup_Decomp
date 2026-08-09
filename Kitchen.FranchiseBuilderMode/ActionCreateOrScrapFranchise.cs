using System;
using KitchenData;
using Unity.Collections;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000013 RID: 19
	public class ActionCreateOrScrapFranchise : FranchiseBuilderSystem
	{
		// Token: 0x06000034 RID: 52 RVA: 0x0000319F File Offset: 0x0000139F
		protected override void Initialise()
		{
			base.Initialise();
			this.Pedestals = base.GetEntityQuery(new ComponentType[] { typeof(CCardPedestal) });
			base.RequireSingletonForUpdate<SCreateFranchiseSelector>();
			base.RequireSingletonForUpdate<SClaimExpSelector>();
		}

		// Token: 0x06000035 RID: 53 RVA: 0x000031DC File Offset: 0x000013DC
		protected override void OnUpdate()
		{
			if (base.HasSingleton<SFranchiseBuilderRewardsGranted>())
			{
				return;
			}
			bool flag = false;
			if (base.HasComponent<CSelectorActivated>(this._SingletonEntityQuery_SCreateFranchiseSelector_4.GetSingleton<SCreateFranchiseSelector>().Selector))
			{
				flag = true;
				this.CreateFranchise(false);
			}
			if (base.HasComponent<CSelectorActivated>(this._SingletonEntityQuery_SClaimExpSelector_5.GetSingleton<SClaimExpSelector>().Selector))
			{
				flag = true;
				this.Scrap();
			}
			if (flag)
			{
				if (base.HasSingleton<SSelectedLocation>())
				{
					int slot = this._SingletonEntityQuery_SSelectedLocation_6.GetSingleton<SSelectedLocation>().Selected.Slot;
					Persistence.FullWorld.Clear(slot);
					base.EntityManager.DestroyEntity(this._SingletonEntityQuery_SSelectedLocation_6.GetSingletonEntity());
				}
				base.World.Add<SFranchiseBuilderRewardsGranted>();
				base.StartSceneTransition(SceneType.Franchise);
			}
		}

		// Token: 0x06000036 RID: 54 RVA: 0x000032EE File Offset: 0x000014EE
		private void DeleteSave()
		{
		}

		// Token: 0x06000037 RID: 55 RVA: 0x000032F0 File Offset: 0x000014F0
		private void Scrap()
		{
			SClaimExpSelector singleton = this._SingletonEntityQuery_SClaimExpSelector_5.GetSingleton<SClaimExpSelector>();
			Entity selector = singleton.Selector;
			if (base.HasComponent<CSelectorActivated>(selector))
			{
				SPlayerLevel orCreate = base.GetOrCreate<SPlayerLevel>();
				(ref orCreate).AdvanceByExp(singleton.ExpValue);
				base.Set<SPlayerLevel>(orCreate);
				base.StartSceneTransition(SceneType.Franchise);
			}
		}

		// Token: 0x06000038 RID: 56 RVA: 0x0000336C File Offset: 0x0000156C
		private void CreateFranchise(bool is_old_franchise = false)
		{
			Entity singletonEntity = this._SingletonEntityQuery_SEndgameStats_7.GetSingletonEntity();
			SEndgameStats singleton = this._SingletonEntityQuery_SEndgameStats_7.GetSingleton<SEndgameStats>();
			NativeArray<CEndgameUnlock> nativeArray = base.GetBuffer<CEndgameUnlock>(singletonEntity).ToNativeArray(Allocator.Temp);
			if (singleton.FranchiseTier == 0 && is_old_franchise)
			{
				return;
			}
			EntityManager entityManager = base.EntityManager;
			Entity entity = entityManager.CreateEntity(new ComponentType[]
			{
				typeof(CFranchiseItem),
				typeof(CFranchiseTier),
				typeof(CPersistThroughSceneChanges)
			});
			entityManager = base.EntityManager;
			entityManager.AddComponentData<CPersistentItem>(entity, new CPersistentItem
			{
				ItemID = AssetReference.FranchiseCardSet,
				Type = PersistentStorageType.FranchiseCardSet
			});
			entityManager = base.EntityManager;
			entityManager.SetComponentData<CFranchiseTier>(entity, new CFranchiseTier
			{
				Tier = singleton.FranchiseTier + (is_old_franchise ? 0 : 1)
			});
			DataObjectList dataObjectList = default(DataObjectList);
			DynamicBuffer<CEndgameUnlock> buffer = base.GetBuffer<CEndgameUnlock>(singletonEntity);
			for (int i = 0; i < buffer.Length; i++)
			{
				if (buffer[i].FromFranchise || (buffer[i].Type == CardType.ThemeUnlock && !is_old_franchise))
				{
					dataObjectList.Add(buffer[i].UnlockID);
				}
			}
			if (!is_old_franchise)
			{
				NativeArray<CCardPedestal> nativeArray2 = this.Pedestals.ToComponentDataArray<CCardPedestal>(Allocator.Temp);
				for (int j = 0; j < nativeArray2.Length; j++)
				{
					if (nativeArray2[j].IsSelected)
					{
						dataObjectList.Add(nativeArray2[j].CardID);
					}
				}
			}
			foreach (CEndgameUnlock cendgameUnlock in nativeArray)
			{
				Unlock unlock;
				if (GameData.Main.TryGet<Unlock>(cendgameUnlock.UnlockID, out unlock, false) && unlock.ParentOption != null)
				{
					using (DataObjectList.ItemComponentEnumerator enumerator2 = dataObjectList.GetEnumerator())
					{
						while (enumerator2.MoveNext())
						{
							if (enumerator2.Current == unlock.ParentOption.ID)
							{
								dataObjectList.AddIfUnique(cendgameUnlock.UnlockID);
								break;
							}
						}
					}
				}
			}
			dataObjectList = dataObjectList.Deduplicate();
			entityManager = base.EntityManager;
			entityManager.SetComponentData<CFranchiseItem>(entity, new CFranchiseItem
			{
				Name = (in singleton.Name),
				Cards = dataObjectList
			});
			base.GetOrCreate<CAchievementNewChefPlusEvent>();
		}

		// Token: 0x0600003A RID: 58 RVA: 0x00003764 File Offset: 0x00001964
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this._SingletonEntityQuery_SCreateFranchiseSelector_4 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadOnly<SCreateFranchiseSelector>() });
			this._SingletonEntityQuery_SClaimExpSelector_5 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadOnly<SClaimExpSelector>() });
			this._SingletonEntityQuery_SSelectedLocation_6 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadOnly<SSelectedLocation>() });
			this._SingletonEntityQuery_SEndgameStats_7 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadOnly<SEndgameStats>() });
		}

		// Token: 0x0400002F RID: 47
		private EntityQuery Pedestals;

		// Token: 0x04000030 RID: 48
		[ReadOnly]
		private EntityQuery _SingletonEntityQuery_SCreateFranchiseSelector_4;

		// Token: 0x04000031 RID: 49
		[ReadOnly]
		private EntityQuery _SingletonEntityQuery_SClaimExpSelector_5;

		// Token: 0x04000032 RID: 50
		[ReadOnly]
		private EntityQuery _SingletonEntityQuery_SSelectedLocation_6;

		// Token: 0x04000033 RID: 51
		[ReadOnly]
		private EntityQuery _SingletonEntityQuery_SEndgameStats_7;
	}
}
