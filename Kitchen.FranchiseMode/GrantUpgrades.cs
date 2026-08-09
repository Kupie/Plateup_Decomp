using System;
using System.Collections.Generic;
using KitchenData;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x020000EC RID: 236
	public class GrantUpgrades : FranchiseSystem
	{
		// Token: 0x06000291 RID: 657 RVA: 0x000100D0 File Offset: 0x0000E2D0
		protected override void OnUpdate()
		{
			GrantUpgrades.<>c__DisplayClass0_0 CS$<>8__locals1 = default(GrantUpgrades.<>c__DisplayClass0_0);
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.ctx = EntityContext.WithTemporaryBuffer(base.EntityManager);
			try
			{
				ForEachLambdaJobDescription entities = base.Entities;
				GrantUpgrades.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(GrantUpgrades.<>c__DisplayClass_OnUpdate_LambdaJob0);
				<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = GrantUpgrades.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
				this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<GrantUpgrades.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
				}
				finally
				{
					this.<>OnUpdate_LambdaJob0_profilerMarker.End();
				}
				<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
			}
			finally
			{
				((IDisposable)CS$<>8__locals1.ctx).Dispose();
			}
		}

		// Token: 0x06000293 RID: 659 RVA: 0x000101B0 File Offset: 0x0000E3B0
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = GrantUpgrades.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			GrantUpgrades.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(GrantUpgrades.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000294 RID: 660 RVA: 0x000101E8 File Offset: 0x0000E3E8
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadOnly<CUpgrade>() };
			entityQueryDesc.None = new ComponentType[] { ComponentType.ReadWrite<CGranted>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x0400026D RID: 621
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x0400026E RID: 622
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x020000EE RID: 238
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000297 RID: 663 RVA: 0x00010284 File Offset: 0x0000E484
			internal void OriginalLambdaBody(Entity e, in CUpgrade upgrade)
			{
				if (upgrade.ID == 0)
				{
					return;
				}
				GameDataObject gameDataObject;
				if (!this.<>4__this.Data.TryGet<GameDataObject>(upgrade.ID, out gameDataObject, false))
				{
					return;
				}
				LayoutProfile layoutProfile = gameDataObject as LayoutProfile;
				if (layoutProfile == null)
				{
					Dish dish = gameDataObject as Dish;
					if (dish == null)
					{
						Contract contract = gameDataObject as Contract;
						if (contract == null)
						{
							Appliance appliance = gameDataObject as Appliance;
							if (appliance == null)
							{
								FranchiseUpgrade franchiseUpgrade = gameDataObject as FranchiseUpgrade;
								RestaurantSetting restaurantSetting;
								if (franchiseUpgrade == null)
								{
									restaurantSetting = gameDataObject as RestaurantSetting;
									if (restaurantSetting == null)
									{
										goto IL_0296;
									}
								}
								else
								{
									using (List<IFranchiseUpgrade>.Enumerator enumerator = franchiseUpgrade.Upgrades.GetEnumerator())
									{
										while (enumerator.MoveNext())
										{
											IFranchiseUpgrade franchiseUpgrade2 = enumerator.Current;
											Entity entity = this.ctx.CreateEntity();
											this.ctx.Set<CPersistThroughSceneChanges>(entity, default(CPersistThroughSceneChanges));
											this.ctx.Set<CSubUpgrade>(entity, new CSubUpgrade
											{
												Parent = e,
												ID = upgrade.ID
											});
											UpgradeHelper.AddUpgrades(franchiseUpgrade2, entity, this.ctx);
										}
										goto IL_0296;
									}
								}
								this.ctx.Set<CSettingUpgrade>(e, new CSettingUpgrade
								{
									SettingID = restaurantSetting.ID
								});
							}
							else
							{
								int num = ((appliance.CrateItem == null) ? AssetReference.ApplianceCrate : appliance.CrateItem.ID);
								this.ctx.Set<CCrate>(e, default(CCrate));
								PersistentStorageType persistentStorageType = PersistentStorageType.Crate;
								Plant plant = appliance as Plant;
								if (plant != null)
								{
									persistentStorageType = (plant.IsSeedling ? PersistentStorageType.GreenhouseSeedling : PersistentStorageType.GreenhousePlant);
									CPlant cplant;
									if (!this.ctx.Require<CPlant>(e, out cplant))
									{
										cplant = new CPlant
										{
											Strength = PlantStrength.Random
										};
									}
									this.ctx.Set<CPlant>(e, cplant);
									if (plant.IsSeedling)
									{
										this.ctx.Add<CSeedling>(e);
									}
								}
								this.ctx.Set<CPersistentItem>(e, new CPersistentItem
								{
									Type = persistentStorageType,
									ItemID = num
								});
								this.ctx.Set<CCrateAppliance>(e, new CCrateAppliance
								{
									Appliance = appliance.ID
								});
							}
						}
						else
						{
							this.ctx.Set<CContractUpgrade>(e, new CContractUpgrade
							{
								ContractID = contract.ID
							});
						}
					}
					else
					{
						this.ctx.Set<CDishUpgrade>(e, new CDishUpgrade
						{
							DishID = dish.ID
						});
					}
				}
				else
				{
					this.ctx.Set<CLayoutUpgrade>(e, new CLayoutUpgrade
					{
						LayoutID = layoutProfile.ID
					});
				}
				IL_0296:
				this.ctx.Set<CGranted>(e, default(CGranted));
			}

			// Token: 0x06000298 RID: 664 RVA: 0x00010550 File Offset: 0x0000E750
			public void ReadFromDisplayClass(ref GrantUpgrades.<>c__DisplayClass0_0 displayClass)
			{
				this.<>4__this = displayClass.<>4__this;
				this.ctx = displayClass.ctx;
			}

			// Token: 0x06000299 RID: 665 RVA: 0x0001056A File Offset: 0x0000E76A
			public void WriteToDisplayClass(ref GrantUpgrades.<>c__DisplayClass0_0 displayClass)
			{
				displayClass.<>4__this = this.<>4__this;
				displayClass.ctx = this.ctx;
			}

			// Token: 0x0600029A RID: 666 RVA: 0x00010584 File Offset: 0x0000E784
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				GrantUpgrades.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x0600029B RID: 667 RVA: 0x000105C8 File Offset: 0x0000E7C8
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref GrantUpgrades.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_upgrade.For(i));
				}
			}

			// Token: 0x0600029C RID: 668 RVA: 0x0001062C File Offset: 0x0000E82C
			public void ScheduleTimeInitialize(GrantUpgrades componentSystem, ref GrantUpgrades.<>c__DisplayClass0_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x0600029D RID: 669 RVA: 0x00010644 File Offset: 0x0000E844
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref GrantUpgrades.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<GrantUpgrades.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000271 RID: 625
			public GrantUpgrades <>4__this;

			// Token: 0x04000272 RID: 626
			public EntityContext ctx;

			// Token: 0x04000273 RID: 627
			private GrantUpgrades.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000274 RID: 628
			[NativeDisableUnsafePtrRestriction]
			private unsafe GrantUpgrades.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000275 RID: 629
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x020000EF RID: 239
			private struct LambdaParameterValueProviders
			{
				// Token: 0x0600029E RID: 670 RVA: 0x00010665 File Offset: 0x0000E865
				public void ScheduleTimeInitialize(GrantUpgrades componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_upgrade.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x0600029F RID: 671 RVA: 0x00010684 File Offset: 0x0000E884
				public GrantUpgrades.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new GrantUpgrades.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_upgrade = this.forParameter_upgrade.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000276 RID: 630
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000277 RID: 631
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CUpgrade> forParameter_upgrade;

				// Token: 0x020000F0 RID: 240
				public struct Runtimes
				{
					// Token: 0x04000278 RID: 632
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000279 RID: 633
					public LambdaParameterValueProvider_IComponentData<CUpgrade>.Runtime runtime_upgrade;
				}
			}
		}
	}
}
