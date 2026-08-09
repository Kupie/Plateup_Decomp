using System;
using KitchenData;
using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000219 RID: 537
	public class PurchaseAfterDuration : RestaurantSystem
	{
		// Token: 0x06000674 RID: 1652 RVA: 0x0001FF70 File Offset: 0x0001E170
		protected override void Initialise()
		{
			base.Initialise();
			this.RebuyChances = base.GetEntityQuery(new ComponentType[] { typeof(CBlueprintRebuyableChance) });
			this.RefreshLetterChances = base.GetEntityQuery(new ComponentType[] { typeof(CBlueprintRefreshChance) });
		}

		// Token: 0x06000675 RID: 1653 RVA: 0x0001FFD4 File Offset: 0x0001E1D4
		protected override void OnUpdate()
		{
			PurchaseAfterDuration.<>c__DisplayClass3_0 CS$<>8__locals1 = default(PurchaseAfterDuration.<>c__DisplayClass3_0);
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.ecb = base.GetCommandBuffer(ECB.End);
			CS$<>8__locals1.player_money = this._SingletonEntityQuery_SMoney_54.GetSingleton<SMoney>();
			CS$<>8__locals1.performed_purchase = false;
			using (NativeArray<CBlueprintRebuyableChance> nativeArray = this.RebuyChances.ToComponentDataArray<CBlueprintRebuyableChance>(Allocator.Temp))
			{
				CS$<>8__locals1.rebuyable_chance = 0f;
				foreach (CBlueprintRebuyableChance cblueprintRebuyableChance in nativeArray)
				{
					CS$<>8__locals1.rebuyable_chance += (1f - CS$<>8__locals1.rebuyable_chance) * cblueprintRebuyableChance.Chance;
				}
				using (NativeArray<CBlueprintRefreshChance> nativeArray2 = this.RefreshLetterChances.ToComponentDataArray<CBlueprintRefreshChance>(Allocator.Temp))
				{
					CS$<>8__locals1.refresh_chance = 0f;
					foreach (CBlueprintRefreshChance cblueprintRefreshChance in nativeArray2)
					{
						CS$<>8__locals1.refresh_chance += (1f - CS$<>8__locals1.refresh_chance) * cblueprintRefreshChance.Chance;
					}
					ForEachLambdaJobDescription entities = base.Entities;
					PurchaseAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(PurchaseAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0);
					<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
					base.CompleteDependency();
					EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
					InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = PurchaseAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
					this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
					try
					{
						InternalCompilerInterface.RunJobChunk<PurchaseAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
					}
					finally
					{
						this.<>OnUpdate_LambdaJob0_profilerMarker.End();
					}
					<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
					if (CS$<>8__locals1.performed_purchase)
					{
						this._SingletonEntityQuery_SMoney_55.SetSingleton<SMoney>(CS$<>8__locals1.player_money);
					}
				}
			}
		}

		// Token: 0x06000677 RID: 1655 RVA: 0x000202A0 File Offset: 0x0001E4A0
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = PurchaseAfterDuration.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			PurchaseAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(PurchaseAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			this._SingletonEntityQuery_SMoney_54 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadOnly<SMoney>() });
			this._SingletonEntityQuery_SMoney_55 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadWrite<SMoney>() });
		}

		// Token: 0x06000678 RID: 1656 RVA: 0x0002032C File Offset: 0x0001E52C
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadOnly<CApplianceBlueprint>(),
				ComponentType.ReadOnly<CShopEntity>(),
				ComponentType.ReadOnly<CTakesDuration>(),
				ComponentType.ReadOnly<CPurchaseAfterDuration>(),
				ComponentType.ReadOnly<CForSale>(),
				ComponentType.ReadOnly<CBeingActedOnBy>(),
				ComponentType.ReadOnly<CPosition>(),
				ComponentType.ReadOnly<CAppliance>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x040004FB RID: 1275
		private EntityQuery RebuyChances;

		// Token: 0x040004FC RID: 1276
		private EntityQuery RefreshLetterChances;

		// Token: 0x040004FD RID: 1277
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x040004FE RID: 1278
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x040004FF RID: 1279
		[ReadOnly]
		private EntityQuery _SingletonEntityQuery_SMoney_54;

		// Token: 0x04000500 RID: 1280
		private EntityQuery _SingletonEntityQuery_SMoney_55;

		// Token: 0x0200021B RID: 539
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x0600067B RID: 1659 RVA: 0x00020414 File Offset: 0x0001E614
			internal void OriginalLambdaBody(Entity e, in CTakesDuration duration, in CApplianceBlueprint app, in CPurchaseAfterDuration change, in CForSale sale, in DynamicBuffer<CBeingActedOnBy> actors, in CPosition pos, in CAppliance letter_appliance)
			{
				if (this.performed_purchase)
				{
					return;
				}
				DynamicBuffer<CBeingActedOnBy> dynamicBuffer = actors;
				if (dynamicBuffer.IsEmpty)
				{
					return;
				}
				if (!duration.Active)
				{
					return;
				}
				if (duration.Remaining <= 0f)
				{
					int num = 0;
					Entity interactor;
					for (;;)
					{
						int num2 = num;
						dynamicBuffer = actors;
						if (num2 >= dynamicBuffer.Length)
						{
							return;
						}
						dynamicBuffer = actors;
						interactor = dynamicBuffer[num].Interactor;
						dynamicBuffer = actors;
						if (!dynamicBuffer[num].IsTransferOnly && this._ComponentDataFromEntity_CItemHolder_0.HasComponent(interactor) && this._ComponentDataFromEntity_CItemHolder_0[interactor].HeldItem == default(Entity) && sale.Price <= this.player_money)
						{
							break;
						}
						num++;
					}
					this.player_money.Amount = this.player_money.Amount - sale.Price;
					this.ecb.RemoveComponent<CTakesDuration>(e);
					this.ecb.RemoveComponent<CDisplayDuration>(e);
					this.ecb.RemoveComponent<CHasIndicator>(e);
					this.ecb.RemoveComponent<CPurchaseAfterDuration>(e);
					this.ecb.RemoveComponent<CForSale>(e);
					if (this.<>4__this.Has<CShowApplianceInfo>(e))
					{
						this.ecb.RemoveComponent<CShowApplianceInfo>(e);
					}
					this.ecb.RemoveComponent<CApplianceBlueprint>(e);
					this.ecb.RemoveComponent<CShopEntity>(e);
					this.ecb.AddComponent<CRemoveView>(e);
					this.ecb.SetComponent<CRequiresView>(e, new CRequiresView
					{
						Type = ViewType.HeldAppliance
					});
					this.ecb.AddComponent<CCreateAppliance>(e, new CCreateAppliance
					{
						ID = app.Appliance
					});
					this.ecb.AddComponent<CHeldBy>(e, new CHeldBy
					{
						Holder = interactor
					});
					this.ecb.AddComponent<CHeldAppliance>(e, default(CHeldAppliance));
					this.ecb.SetComponent<CItemHolder>(interactor, new CItemHolder
					{
						HeldItem = e
					});
					this.performed_purchase = true;
					if (!app.IsCopy && global::UnityEngine.Random.value < this.rebuyable_chance)
					{
						Entity entity = this.ecb.CreateEntity();
						this.ecb.AddComponent<CCreateAppliance>(entity, new CCreateAppliance
						{
							ID = letter_appliance.ID
						});
						this.ecb.AddComponent<CPosition>(entity, new CPosition(pos));
						this.ecb.AddComponent<CApplianceBlueprint>(entity, new CApplianceBlueprint
						{
							Appliance = app.Appliance
						});
						if (this.<>4__this.Has<CShowApplianceInfo>(e))
						{
							this.ecb.AddComponent<CShowApplianceInfo>(entity, new CShowApplianceInfo
							{
								Appliance = app.Appliance,
								Price = sale.Price,
								ShowPrice = true
							});
						}
						this.ecb.AddComponent<CForSale>(entity, new CForSale
						{
							Price = sale.Price
						});
						this.ecb.AddComponent<CShopEntity>(entity, default(CShopEntity));
					}
					if (!app.IsCopy && global::UnityEngine.Random.value < this.refresh_chance)
					{
						Entity entity2 = this.ecb.CreateEntity();
						this.ecb.AddComponent<CNewShop>(entity2, new CNewShop
						{
							Tags = (ShoppingTags.Technology | ShoppingTags.FrontOfHouse | ShoppingTags.Plumbing | ShoppingTags.Cooking | ShoppingTags.Automation | ShoppingTags.Misc | ShoppingTags.Office),
							FixedLocation = true,
							Location = pos
						});
					}
					return;
				}
			}

			// Token: 0x0600067C RID: 1660 RVA: 0x00020794 File Offset: 0x0001E994
			public void ReadFromDisplayClass(ref PurchaseAfterDuration.<>c__DisplayClass3_0 displayClass)
			{
				this.performed_purchase = displayClass.performed_purchase;
				this.player_money = displayClass.player_money;
				this.ecb = displayClass.ecb;
				this.<>4__this = displayClass.<>4__this;
				this.rebuyable_chance = displayClass.rebuyable_chance;
				this.refresh_chance = displayClass.refresh_chance;
			}

			// Token: 0x0600067D RID: 1661 RVA: 0x000207EC File Offset: 0x0001E9EC
			public void WriteToDisplayClass(ref PurchaseAfterDuration.<>c__DisplayClass3_0 displayClass)
			{
				displayClass.performed_purchase = this.performed_purchase;
				displayClass.player_money = this.player_money;
				displayClass.ecb = this.ecb;
				displayClass.<>4__this = this.<>4__this;
				displayClass.rebuyable_chance = this.rebuyable_chance;
				displayClass.refresh_chance = this.refresh_chance;
			}

			// Token: 0x0600067E RID: 1662 RVA: 0x00020844 File Offset: 0x0001EA44
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				PurchaseAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x0600067F RID: 1663 RVA: 0x00020888 File Offset: 0x0001EA88
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref PurchaseAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					Entity entity = *runtimes.runtime_e.For(i);
					ref CTakesDuration ptr = ref runtimes.runtime_duration.For(i);
					ref CApplianceBlueprint ptr2 = ref runtimes.runtime_app.For(i);
					CPurchaseAfterDuration cpurchaseAfterDuration = runtimes.runtime_change.For(i);
					ref CForSale ptr3 = ref runtimes.runtime_sale.For(i);
					DynamicBuffer<CBeingActedOnBy> dynamicBuffer = runtimes.runtime_actors.For(i);
					this.OriginalLambdaBody(entity, in ptr, in ptr2, in cpurchaseAfterDuration, in ptr3, in dynamicBuffer, runtimes.runtime_pos.For(i), runtimes.runtime_letter_appliance.For(i));
				}
			}

			// Token: 0x06000680 RID: 1664 RVA: 0x00020956 File Offset: 0x0001EB56
			public void ScheduleTimeInitialize(PurchaseAfterDuration componentSystem, ref PurchaseAfterDuration.<>c__DisplayClass3_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
				this._ComponentDataFromEntity_CItemHolder_0 = componentSystem.GetComponentDataFromEntity<CItemHolder>(true);
			}

			// Token: 0x06000681 RID: 1665 RVA: 0x0002097C File Offset: 0x0001EB7C
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref PurchaseAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<PurchaseAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000507 RID: 1287
			public bool performed_purchase;

			// Token: 0x04000508 RID: 1288
			public SMoney player_money;

			// Token: 0x04000509 RID: 1289
			public EntityCommandBuffer ecb;

			// Token: 0x0400050A RID: 1290
			public PurchaseAfterDuration <>4__this;

			// Token: 0x0400050B RID: 1291
			public float rebuyable_chance;

			// Token: 0x0400050C RID: 1292
			public float refresh_chance;

			// Token: 0x0400050D RID: 1293
			[ReadOnly]
			[NoAlias]
			private ComponentDataFromEntity<CItemHolder> _ComponentDataFromEntity_CItemHolder_0;

			// Token: 0x0400050E RID: 1294
			private PurchaseAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x0400050F RID: 1295
			[NativeDisableUnsafePtrRestriction]
			private unsafe PurchaseAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000510 RID: 1296
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x0200021C RID: 540
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000682 RID: 1666 RVA: 0x000209A0 File Offset: 0x0001EBA0
				public void ScheduleTimeInitialize(PurchaseAfterDuration componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_duration.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_app.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_change.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_sale.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_actors.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_pos.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_letter_appliance.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x06000683 RID: 1667 RVA: 0x00020A18 File Offset: 0x0001EC18
				public PurchaseAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new PurchaseAfterDuration.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_duration = this.forParameter_duration.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_app = this.forParameter_app.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_change = this.forParameter_change.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_sale = this.forParameter_sale.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_actors = this.forParameter_actors.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_pos = this.forParameter_pos.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_letter_appliance = this.forParameter_letter_appliance.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000511 RID: 1297
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000512 RID: 1298
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CTakesDuration> forParameter_duration;

				// Token: 0x04000513 RID: 1299
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CApplianceBlueprint> forParameter_app;

				// Token: 0x04000514 RID: 1300
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData_Tag<CPurchaseAfterDuration> forParameter_change;

				// Token: 0x04000515 RID: 1301
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CForSale> forParameter_sale;

				// Token: 0x04000516 RID: 1302
				[ReadOnly]
				private LambdaParameterValueProvider_DynamicBuffer<CBeingActedOnBy> forParameter_actors;

				// Token: 0x04000517 RID: 1303
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CPosition> forParameter_pos;

				// Token: 0x04000518 RID: 1304
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CAppliance> forParameter_letter_appliance;

				// Token: 0x0200021D RID: 541
				public struct Runtimes
				{
					// Token: 0x04000519 RID: 1305
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x0400051A RID: 1306
					public LambdaParameterValueProvider_IComponentData<CTakesDuration>.Runtime runtime_duration;

					// Token: 0x0400051B RID: 1307
					public LambdaParameterValueProvider_IComponentData<CApplianceBlueprint>.Runtime runtime_app;

					// Token: 0x0400051C RID: 1308
					public LambdaParameterValueProvider_IComponentData_Tag<CPurchaseAfterDuration>.Runtime runtime_change;

					// Token: 0x0400051D RID: 1309
					public LambdaParameterValueProvider_IComponentData<CForSale>.Runtime runtime_sale;

					// Token: 0x0400051E RID: 1310
					public LambdaParameterValueProvider_DynamicBuffer<CBeingActedOnBy>.Runtime runtime_actors;

					// Token: 0x0400051F RID: 1311
					public LambdaParameterValueProvider_IComponentData<CPosition>.Runtime runtime_pos;

					// Token: 0x04000520 RID: 1312
					public LambdaParameterValueProvider_IComponentData<CAppliance>.Runtime runtime_letter_appliance;
				}
			}
		}
	}
}
