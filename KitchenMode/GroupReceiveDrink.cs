using System;
using KitchenData;
using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x020003EC RID: 1004
	public class GroupReceiveDrink : GameSystemBase
	{
		// Token: 0x06000B0F RID: 2831 RVA: 0x0002D448 File Offset: 0x0002B648
		protected override void Initialise()
		{
			base.Initialise();
			base.RequireForUpdate(base.GetEntityQuery(new ComponentType[] { typeof(CWantsDrink) }));
		}

		// Token: 0x06000B10 RID: 2832 RVA: 0x0002D478 File Offset: 0x0002B678
		protected override void OnUpdate()
		{
			GroupReceiveDrink.<>c__DisplayClass1_0 CS$<>8__locals1 = default(GroupReceiveDrink.<>c__DisplayClass1_0);
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.ecb = base.GetCommandBuffer(ECB.End);
			EntityManager entityManager = base.EntityManager;
			SGameTime time = base.Time;
			CS$<>8__locals1.data = base.Data;
			CS$<>8__locals1.has_found_item = false;
			ForEachLambdaJobDescription entities = base.Entities;
			GroupReceiveDrink.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(GroupReceiveDrink.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = GroupReceiveDrink.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<GroupReceiveDrink.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
		}

		// Token: 0x06000B12 RID: 2834 RVA: 0x0002D568 File Offset: 0x0002B768
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = GroupReceiveDrink.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			GroupReceiveDrink.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(GroupReceiveDrink.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000B13 RID: 2835 RVA: 0x0002D5A0 File Offset: 0x0002B7A0
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadWrite<CGroupReward>(),
				ComponentType.ReadWrite<CPatience>(),
				ComponentType.ReadWrite<CWantsDrink>(),
				ComponentType.ReadOnly<CCustomerSettings>(),
				ComponentType.ReadOnly<CAssignedTable>()
			};
			entityQueryDesc.Any = new ComponentType[] { ComponentType.ReadWrite<CAtTable>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x04000A7E RID: 2686
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000A7F RID: 2687
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x020003EE RID: 1006
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000B16 RID: 2838 RVA: 0x0002D67C File Offset: 0x0002B87C
			internal void OriginalLambdaBody(Entity e, ref CGroupReward reward, ref CPatience patience, ref CWantsDrink drink, in CCustomerSettings settings, in CAssignedTable table_set)
			{
				if (this.has_found_item)
				{
					return;
				}
				DynamicBuffer<CTableSetGrabPoints> dynamicBuffer = this._BufferFromEntity_CTableSetGrabPoints_0[table_set];
				for (int i = 0; i < dynamicBuffer.Length; i++)
				{
					CTableSetGrabPoints ctableSetGrabPoints = dynamicBuffer[i];
					CItemHolder citemHolder = this._ComponentDataFromEntity_CItemHolder_1[ctableSetGrabPoints];
					if (!(citemHolder.HeldItem == default(Entity)) && this._ComponentDataFromEntity_CItem_2.HasComponent(citemHolder.HeldItem))
					{
						CItem citem = this._ComponentDataFromEntity_CItem_2[citemHolder.HeldItem];
						if (this._ComponentDataFromEntity_CDrink_3.HasComponent(citemHolder.HeldItem) && drink.TimeToNextDrink <= 0f)
						{
							CDrink cdrink = this._ComponentDataFromEntity_CDrink_3[citemHolder.HeldItem];
							int num = drink.Drink.Score(cdrink);
							drink.TimeToNextDrink = 120f;
							settings.AddPatience(ref patience, settings.Patience.DrinkDeliverBonus + (float)(10 * num), false);
							reward.Amount += this.data.Get<Item>(citem).Reward;
							this.ecb.SetComponent<CItemHolder>(ctableSetGrabPoints, default(CItemHolder));
							this.ecb.DestroyEntity(citemHolder.HeldItem);
							this.has_found_item = true;
						}
					}
				}
			}

			// Token: 0x06000B17 RID: 2839 RVA: 0x0002D7F1 File Offset: 0x0002B9F1
			public void ReadFromDisplayClass(ref GroupReceiveDrink.<>c__DisplayClass1_0 displayClass)
			{
				this.has_found_item = displayClass.has_found_item;
				this.data = displayClass.data;
				this.ecb = displayClass.ecb;
			}

			// Token: 0x06000B18 RID: 2840 RVA: 0x0002D817 File Offset: 0x0002BA17
			public void WriteToDisplayClass(ref GroupReceiveDrink.<>c__DisplayClass1_0 displayClass)
			{
				displayClass.has_found_item = this.has_found_item;
				displayClass.data = this.data;
				displayClass.ecb = this.ecb;
			}

			// Token: 0x06000B19 RID: 2841 RVA: 0x0002D840 File Offset: 0x0002BA40
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				GroupReceiveDrink.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000B1A RID: 2842 RVA: 0x0002D884 File Offset: 0x0002BA84
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref GroupReceiveDrink.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_reward.For(i), runtimes.runtime_patience.For(i), runtimes.runtime_drink.For(i), runtimes.runtime_settings.For(i), runtimes.runtime_table_set.For(i));
				}
			}

			// Token: 0x06000B1B RID: 2843 RVA: 0x0002D924 File Offset: 0x0002BB24
			public void ScheduleTimeInitialize(GroupReceiveDrink componentSystem, ref GroupReceiveDrink.<>c__DisplayClass1_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
				this._BufferFromEntity_CTableSetGrabPoints_0 = componentSystem.GetBufferFromEntity<CTableSetGrabPoints>(false);
				this._ComponentDataFromEntity_CItemHolder_1 = componentSystem.GetComponentDataFromEntity<CItemHolder>(true);
				this._ComponentDataFromEntity_CItem_2 = componentSystem.GetComponentDataFromEntity<CItem>(true);
				this._ComponentDataFromEntity_CDrink_3 = componentSystem.GetComponentDataFromEntity<CDrink>(true);
			}

			// Token: 0x06000B1C RID: 2844 RVA: 0x0002D97C File Offset: 0x0002BB7C
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref GroupReceiveDrink.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<GroupReceiveDrink.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000A84 RID: 2692
			public bool has_found_item;

			// Token: 0x04000A85 RID: 2693
			public GameData data;

			// Token: 0x04000A86 RID: 2694
			public EntityCommandBuffer ecb;

			// Token: 0x04000A87 RID: 2695
			[NoAlias]
			private BufferFromEntity<CTableSetGrabPoints> _BufferFromEntity_CTableSetGrabPoints_0;

			// Token: 0x04000A88 RID: 2696
			[ReadOnly]
			[NoAlias]
			private ComponentDataFromEntity<CItemHolder> _ComponentDataFromEntity_CItemHolder_1;

			// Token: 0x04000A89 RID: 2697
			[NoAlias]
			[ReadOnly]
			private ComponentDataFromEntity<CItem> _ComponentDataFromEntity_CItem_2;

			// Token: 0x04000A8A RID: 2698
			[NoAlias]
			[ReadOnly]
			private ComponentDataFromEntity<CDrink> _ComponentDataFromEntity_CDrink_3;

			// Token: 0x04000A8B RID: 2699
			private GroupReceiveDrink.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000A8C RID: 2700
			[NativeDisableUnsafePtrRestriction]
			private unsafe GroupReceiveDrink.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000A8D RID: 2701
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x020003EF RID: 1007
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000B1D RID: 2845 RVA: 0x0002D9A0 File Offset: 0x0002BBA0
				public void ScheduleTimeInitialize(GroupReceiveDrink componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_reward.ScheduleTimeInitialize(componentSystem, false);
					this.forParameter_patience.ScheduleTimeInitialize(componentSystem, false);
					this.forParameter_drink.ScheduleTimeInitialize(componentSystem, false);
					this.forParameter_settings.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_table_set.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x06000B1E RID: 2846 RVA: 0x0002D9FC File Offset: 0x0002BBFC
				public GroupReceiveDrink.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new GroupReceiveDrink.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_reward = this.forParameter_reward.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_patience = this.forParameter_patience.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_drink = this.forParameter_drink.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_settings = this.forParameter_settings.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_table_set = this.forParameter_table_set.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000A8E RID: 2702
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000A8F RID: 2703
				private LambdaParameterValueProvider_IComponentData<CGroupReward> forParameter_reward;

				// Token: 0x04000A90 RID: 2704
				private LambdaParameterValueProvider_IComponentData<CPatience> forParameter_patience;

				// Token: 0x04000A91 RID: 2705
				private LambdaParameterValueProvider_IComponentData<CWantsDrink> forParameter_drink;

				// Token: 0x04000A92 RID: 2706
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CCustomerSettings> forParameter_settings;

				// Token: 0x04000A93 RID: 2707
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CAssignedTable> forParameter_table_set;

				// Token: 0x020003F0 RID: 1008
				public struct Runtimes
				{
					// Token: 0x04000A94 RID: 2708
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000A95 RID: 2709
					public LambdaParameterValueProvider_IComponentData<CGroupReward>.Runtime runtime_reward;

					// Token: 0x04000A96 RID: 2710
					public LambdaParameterValueProvider_IComponentData<CPatience>.Runtime runtime_patience;

					// Token: 0x04000A97 RID: 2711
					public LambdaParameterValueProvider_IComponentData<CWantsDrink>.Runtime runtime_drink;

					// Token: 0x04000A98 RID: 2712
					public LambdaParameterValueProvider_IComponentData<CCustomerSettings>.Runtime runtime_settings;

					// Token: 0x04000A99 RID: 2713
					public LambdaParameterValueProvider_IComponentData<CAssignedTable>.Runtime runtime_table_set;
				}
			}
		}
	}
}
