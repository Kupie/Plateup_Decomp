using System;
using System.Collections.Generic;
using KitchenData;
using Sirenix.Utilities;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020001C9 RID: 457
	public class DelegateUnlockSystem : RestaurantSystem
	{
		// Token: 0x0600059F RID: 1439 RVA: 0x0001B564 File Offset: 0x00019764
		protected override void Initialise()
		{
			base.Initialise();
			this.CurrentUnlocks = base.GetEntityQuery(new ComponentType[] { typeof(CProgressionUnlock) });
			this.AllChoices = base.GetEntityQuery(new ComponentType[]
			{
				typeof(CProgressionOption),
				typeof(CProgressionOption.Selected)
			});
		}

		// Token: 0x060005A0 RID: 1440 RVA: 0x0001B5E0 File Offset: 0x000197E0
		protected override void OnUpdate()
		{
			DelegateUnlockSystem.<>c__DisplayClass3_0 CS$<>8__locals1 = default(DelegateUnlockSystem.<>c__DisplayClass3_0);
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.ecb = new EntityCommandBuffer(Allocator.TempJob);
			CS$<>8__locals1.ctx = new EntityContext(base.EntityManager, CS$<>8__locals1.ecb);
			CS$<>8__locals1.unlocks = this.CurrentUnlocks.ToComponentDataArray<CProgressionUnlock>(Allocator.Temp);
			try
			{
				CS$<>8__locals1.new_unlocks = this.AllChoices.ToComponentDataArray<CProgressionOption>(Allocator.Temp);
				try
				{
					ForEachLambdaJobDescription entities = base.Entities;
					DelegateUnlockSystem.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(DelegateUnlockSystem.<>c__DisplayClass_OnUpdate_LambdaJob0);
					<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
					base.CompleteDependency();
					EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
					InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = DelegateUnlockSystem.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
					this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
					try
					{
						InternalCompilerInterface.RunJobChunk<DelegateUnlockSystem.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
					}
					finally
					{
						this.<>OnUpdate_LambdaJob0_profilerMarker.End();
					}
					<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
					CS$<>8__locals1.ecb.Playback(base.EntityManager);
					CS$<>8__locals1.ecb.Dispose();
				}
				finally
				{
					((IDisposable)CS$<>8__locals1.new_unlocks).Dispose();
				}
			}
			finally
			{
				((IDisposable)CS$<>8__locals1.unlocks).Dispose();
			}
		}

		// Token: 0x060005A2 RID: 1442 RVA: 0x0001B758 File Offset: 0x00019958
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = DelegateUnlockSystem.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			DelegateUnlockSystem.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(DelegateUnlockSystem.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x060005A3 RID: 1443 RVA: 0x0001B790 File Offset: 0x00019990
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadOnly<CProgressionOption>(),
				ComponentType.ReadOnly<CProgressionOption.Selected>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x04000455 RID: 1109
		public EntityQuery CurrentUnlocks;

		// Token: 0x04000456 RID: 1110
		public EntityQuery AllChoices;

		// Token: 0x04000457 RID: 1111
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000458 RID: 1112
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x020001CB RID: 459
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x060005A6 RID: 1446 RVA: 0x0001B818 File Offset: 0x00019A18
			internal void OriginalLambdaBody(Entity e, in CProgressionOption unlock, in CProgressionOption.Selected selected)
			{
				CardType cardType = CardType.Default;
				Unlock unlock2;
				Contract contract;
				if (this.<>4__this.Data.TryGet<Unlock>(unlock.ID, out unlock2, false))
				{
					cardType = unlock2.CardType;
					if (cardType != CardType.FranchiseTier || unlock.FromFranchise)
					{
						if (!unlock2.ItemRewards.IsNullOrEmpty<Unlock.ItemReward>())
						{
							foreach (Unlock.ItemReward itemReward in unlock2.ItemRewards)
							{
								this.ecb.AddComponent<CUnlockRewardBoost>(this.ecb.CreateEntity(), new CUnlockRewardBoost
								{
									ItemID = itemReward.Item.ID,
									Amount = itemReward.RewardAmount
								});
							}
						}
						if (unlock2.HasSubOptions && unlock2.OptionCard1 != null && unlock2.OptionCard2 != null)
						{
							bool flag = false;
							foreach (CProgressionUnlock cprogressionUnlock in this.unlocks)
							{
								if (cprogressionUnlock.ID == unlock2.OptionCard1.ID || cprogressionUnlock.ID == unlock2.OptionCard2.ID)
								{
									flag = true;
								}
							}
							foreach (CProgressionOption cprogressionOption in this.new_unlocks)
							{
								if (cprogressionOption.ID == unlock2.OptionCard1.ID || cprogressionOption.ID == unlock2.OptionCard2.ID)
								{
									flag = true;
								}
							}
							if (!flag)
							{
								this.ecb.AddComponent<CSubcardChoice>(this.ecb.CreateEntity(), new CSubcardChoice
								{
									Choice1 = unlock2.OptionCard1.ID,
									Choice2 = unlock2.OptionCard2.ID,
									FromFranchise = unlock.FromFranchise
								});
							}
						}
						SKitchenParameters singleton = this.<>4__this.GetSingleton<SKitchenParameters>();
						singleton.Parameters.CustomersPerHourReduction = singleton.Parameters.CustomersPerHourReduction + (float)unlock2.CustomerMultiplier.Value();
						this.<>4__this.SetSingleton<SKitchenParameters>(singleton);
						UnlockCard unlockCard = unlock2 as UnlockCard;
						if (unlockCard == null)
						{
							Dish dish = unlock2 as Dish;
							if (dish != null)
							{
								this.ecb.AddComponent<CNewDish>(this.ecb.CreateEntity(), new CNewDish
								{
									ID = dish.ID,
									ShowRecipe = (!dish.SkipOwnRecipe && !this.<>4__this.Has<CSkipShowingRecipe>(e))
								});
								if (dish.AddsStatuses == null)
								{
									goto IL_057B;
								}
								using (List<RestaurantStatus>.Enumerator enumerator4 = dish.AddsStatuses.GetEnumerator())
								{
									while (enumerator4.MoveNext())
									{
										RestaurantStatus restaurantStatus = enumerator4.Current;
										this.<>4__this.AddStatus(restaurantStatus);
									}
									goto IL_057B;
								}
							}
							Debug.LogError(string.Format("No handler for unlock type {0} (ID: {1})", unlock2, unlock.ID));
						}
						else
						{
							for (int i = 0; i < unlockCard.Effects.Count; i++)
							{
								UnlockEffect unlockEffect = unlockCard.Effects[i];
								if (!(unlockEffect is ParameterEffect))
								{
									if (!(unlockEffect is GlobalEffect))
									{
										StatusEffect statusEffect = unlockEffect as StatusEffect;
										if (statusEffect == null)
										{
											ThemeAddEffect themeAddEffect = unlockEffect as ThemeAddEffect;
											if (themeAddEffect == null)
											{
												ShopEffect shopEffect = unlockEffect as ShopEffect;
												if (shopEffect == null)
												{
													StartBonusEffect startBonusEffect = unlockEffect as StartBonusEffect;
													if (startBonusEffect == null)
													{
														EnableGroupEffect enableGroupEffect = unlockEffect as EnableGroupEffect;
														if (enableGroupEffect == null)
														{
															CustomerSpawnEffect customerSpawnEffect = unlockEffect as CustomerSpawnEffect;
															if (customerSpawnEffect == null)
															{
																AddCardPackEffect addCardPackEffect = unlockEffect as AddCardPackEffect;
																if (addCardPackEffect != null)
																{
																	this.ecb.AddComponent<CAddUnlockPack>(this.ecb.CreateEntity(), new CAddUnlockPack
																	{
																		PackID = addCardPackEffect.Pack.ID
																	});
																}
															}
															else
															{
																Entity entity = this.ctx.CreateEntity();
																this.ctx.Set<CCustomerSpawnModifier>(entity, new CCustomerSpawnModifier
																{
																	BaseCustomerMultiplier = customerSpawnEffect.Base,
																	PerDayCustomerMultiplier = customerSpawnEffect.PerDay
																});
															}
														}
														else
														{
															Entity entity2 = this.ctx.CreateEntity();
															this.ctx.Set<CCustomerSpawnDefinition>(entity2, new CCustomerSpawnDefinition(enableGroupEffect.Probability));
															this.ctx.Set<CCustomerType>(entity2, new CCustomerType(enableGroupEffect.EnableType.ID));
														}
													}
													else
													{
														startBonusEffect.Apply(this.ctx);
													}
												}
												else
												{
													shopEffect.Apply(this.ctx);
												}
											}
											else
											{
												this.<>4__this.SetTheme(themeAddEffect.AddsTheme);
											}
										}
										else
										{
											this.<>4__this.AddStatus(statusEffect.Status);
										}
									}
									else
									{
										this.ecb.AddComponent<CNewEffectUnlock>(this.ecb.CreateEntity(), new CNewEffectUnlock
										{
											ID = unlockCard.ID,
											Index = i
										});
									}
								}
								else
								{
									this.ecb.AddComponent<CNewParameterChange>(this.ecb.CreateEntity(), new CNewParameterChange
									{
										ID = unlockCard.ID,
										Index = i
									});
								}
							}
						}
					}
				}
				else if (this.<>4__this.Data.TryGet<Contract>(unlock.ID, out contract, false))
				{
					cardType = CardType.Contract;
					this.<>4__this.AddStatus(contract.Status);
				}
				IL_057B:
				Entity entity3 = this.ecb.CreateEntity();
				this.ecb.AddComponent<CProgressionUnlock>(entity3, new CProgressionUnlock
				{
					ID = unlock.ID,
					FromFranchise = unlock.FromFranchise,
					Type = cardType
				});
				this.ecb.DestroyEntity(e);
			}

			// Token: 0x060005A7 RID: 1447 RVA: 0x0001BE24 File Offset: 0x0001A024
			public void ReadFromDisplayClass(ref DelegateUnlockSystem.<>c__DisplayClass3_0 displayClass)
			{
				this.<>4__this = displayClass.<>4__this;
				this.ecb = displayClass.ecb;
				this.unlocks = displayClass.unlocks;
				this.new_unlocks = displayClass.new_unlocks;
				this.ctx = displayClass.ctx;
			}

			// Token: 0x060005A8 RID: 1448 RVA: 0x0001BE62 File Offset: 0x0001A062
			public void WriteToDisplayClass(ref DelegateUnlockSystem.<>c__DisplayClass3_0 displayClass)
			{
				displayClass.<>4__this = this.<>4__this;
				displayClass.ecb = this.ecb;
				displayClass.unlocks = this.unlocks;
				displayClass.new_unlocks = this.new_unlocks;
				displayClass.ctx = this.ctx;
			}

			// Token: 0x060005A9 RID: 1449 RVA: 0x0001BEA0 File Offset: 0x0001A0A0
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				DelegateUnlockSystem.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x060005AA RID: 1450 RVA: 0x0001BEE4 File Offset: 0x0001A0E4
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref DelegateUnlockSystem.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					Entity entity = *runtimes.runtime_e.For(i);
					ref CProgressionOption ptr = ref runtimes.runtime_unlock.For(i);
					CProgressionOption.Selected selected = runtimes.runtime_selected.For(i);
					this.OriginalLambdaBody(entity, in ptr, in selected);
				}
			}

			// Token: 0x060005AB RID: 1451 RVA: 0x0001BF5F File Offset: 0x0001A15F
			public void ScheduleTimeInitialize(DelegateUnlockSystem componentSystem, ref DelegateUnlockSystem.<>c__DisplayClass3_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x060005AC RID: 1452 RVA: 0x0001BF78 File Offset: 0x0001A178
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref DelegateUnlockSystem.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<DelegateUnlockSystem.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x0400045E RID: 1118
			public DelegateUnlockSystem <>4__this;

			// Token: 0x0400045F RID: 1119
			public EntityCommandBuffer ecb;

			// Token: 0x04000460 RID: 1120
			public NativeArray<CProgressionUnlock> unlocks;

			// Token: 0x04000461 RID: 1121
			public NativeArray<CProgressionOption> new_unlocks;

			// Token: 0x04000462 RID: 1122
			public EntityContext ctx;

			// Token: 0x04000463 RID: 1123
			private DelegateUnlockSystem.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000464 RID: 1124
			[NativeDisableUnsafePtrRestriction]
			private unsafe DelegateUnlockSystem.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000465 RID: 1125
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x020001CC RID: 460
			private struct LambdaParameterValueProviders
			{
				// Token: 0x060005AD RID: 1453 RVA: 0x0001BF99 File Offset: 0x0001A199
				public void ScheduleTimeInitialize(DelegateUnlockSystem componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_unlock.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_selected.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x060005AE RID: 1454 RVA: 0x0001BFC4 File Offset: 0x0001A1C4
				public DelegateUnlockSystem.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new DelegateUnlockSystem.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_unlock = this.forParameter_unlock.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_selected = this.forParameter_selected.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000466 RID: 1126
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000467 RID: 1127
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CProgressionOption> forParameter_unlock;

				// Token: 0x04000468 RID: 1128
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData_Tag<CProgressionOption.Selected> forParameter_selected;

				// Token: 0x020001CD RID: 461
				public struct Runtimes
				{
					// Token: 0x04000469 RID: 1129
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x0400046A RID: 1130
					public LambdaParameterValueProvider_IComponentData<CProgressionOption>.Runtime runtime_unlock;

					// Token: 0x0400046B RID: 1131
					public LambdaParameterValueProvider_IComponentData_Tag<CProgressionOption.Selected>.Runtime runtime_selected;
				}
			}
		}
	}
}
