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
	// Token: 0x02000484 RID: 1156
	[UpdateInGroup(typeof(UpdateCustomerStatesGroup))]
	public class GroupHandleReadyToOrder : GameSystemBase
	{
		// Token: 0x06000CD8 RID: 3288 RVA: 0x0003741C File Offset: 0x0003561C
		protected override void Initialise()
		{
			base.Initialise();
			this.Sides = base.GetEntityQuery(new ComponentType[] { typeof(CMenuItemSide) });
			this.Starters = base.GetEntityQuery(new ComponentType[] { typeof(CMenuItemStarter) });
			base.RequireForUpdate(base.GetEntityQuery(new ComponentType[] { typeof(CGroupReadyToOrder) }));
		}

		// Token: 0x06000CD9 RID: 3289 RVA: 0x000374A8 File Offset: 0x000356A8
		protected override void OnUpdate()
		{
			GroupHandleReadyToOrder.<>c__DisplayClass3_0 CS$<>8__locals1 = default(GroupHandleReadyToOrder.<>c__DisplayClass3_0);
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.ecb = base.GetCommandBuffer(ECB.StateChanges);
			GameData data = base.Data;
			CS$<>8__locals1.side_count = this.Sides.CalculateEntityCount();
			CS$<>8__locals1.starter_count = this.Starters.CalculateEntityCount();
			CS$<>8__locals1.has_instant_order = base.HasStatus(RestaurantStatus.CustomersOrderImmediately);
			ForEachLambdaJobDescription entities = base.Entities;
			GroupHandleReadyToOrder.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(GroupHandleReadyToOrder.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = GroupHandleReadyToOrder.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<GroupHandleReadyToOrder.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
		}

		// Token: 0x06000CDB RID: 3291 RVA: 0x000375B8 File Offset: 0x000357B8
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = GroupHandleReadyToOrder.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			GroupHandleReadyToOrder.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(GroupHandleReadyToOrder.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000CDC RID: 3292 RVA: 0x000375F0 File Offset: 0x000357F0
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadOnly<CGroupReadyToOrder>(),
				ComponentType.ReadWrite<CPatience>(),
				ComponentType.ReadOnly<CGroupMealPhase>(),
				ComponentType.ReadOnly<CCustomerSettings>(),
				ComponentType.ReadOnly<CGroupMember>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x04000C55 RID: 3157
		private EntityQuery Sides;

		// Token: 0x04000C56 RID: 3158
		private EntityQuery Starters;

		// Token: 0x04000C57 RID: 3159
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000C58 RID: 3160
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x02000486 RID: 1158
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000CDF RID: 3295 RVA: 0x000376A8 File Offset: 0x000358A8
			internal void OriginalLambdaBody(Entity e, ref CPatience patience, in CGroupMealPhase phase, in CCustomerSettings settings, in DynamicBuffer<CGroupMember> group)
			{
				if (!this._ComponentDataFromEntity_CGroupPromptedForOrder_0.HasComponent(e) && !this.has_instant_order)
				{
					return;
				}
				DynamicBuffer<CRequestWaitingForItem> dynamicBuffer = this.ecb.AddBuffer<CRequestWaitingForItem>(e);
				float num = 1f - Mathf.Pow(1f - GameData.Main.Difficulty.CustomerStarterChance * settings.Ordering.StarterModifier, (float)this.starter_count);
				float num2 = 1f - Mathf.Pow(1f - GameData.Main.Difficulty.CustomerSideChance * settings.Ordering.SidesModifier, (float)this.side_count);
				bool flag = global::UnityEngine.Random.value < num2;
				int num3 = 0;
				for (;;)
				{
					int num4 = num3;
					DynamicBuffer<CGroupMember> dynamicBuffer2 = group;
					if (num4 >= dynamicBuffer2.Length)
					{
						break;
					}
					if (num3 <= 0 || phase != MenuPhase.Starter || (global::UnityEngine.Random.value < num || settings.Ordering.GroupOrdersSame))
					{
						dynamicBuffer.Add(new CRequestWaitingForItem
						{
							MemberIndex = num3,
							Phase = phase
						});
						bool flag2 = global::UnityEngine.Random.value < num2;
						if (settings.Ordering.GroupOrdersSame)
						{
							flag2 = flag;
						}
						if (phase == MenuPhase.Main && flag2)
						{
							dynamicBuffer.Add(new CRequestWaitingForItem
							{
								MemberIndex = num3,
								Phase = MenuPhase.Side
							});
						}
					}
					num3++;
				}
				CCustomerSettings ccustomerSettings = settings;
				patience = ccustomerSettings.NewPhase(PatienceReason.WaitForFood);
				this.ecb.RemoveComponent<CGroupReadyToOrder>(e);
				this.ecb.RemoveComponent<CGroupPromptedForOrder>(e);
				this.ecb.AddComponent<CGroupAwaitingOrder>(e);
				this.ecb.AddComponent<CGroupStateChanged>(e);
			}

			// Token: 0x06000CE0 RID: 3296 RVA: 0x00037865 File Offset: 0x00035A65
			public void ReadFromDisplayClass(ref GroupHandleReadyToOrder.<>c__DisplayClass3_0 displayClass)
			{
				this.has_instant_order = displayClass.has_instant_order;
				this.ecb = displayClass.ecb;
				this.starter_count = displayClass.starter_count;
				this.side_count = displayClass.side_count;
			}

			// Token: 0x06000CE1 RID: 3297 RVA: 0x00037897 File Offset: 0x00035A97
			public void WriteToDisplayClass(ref GroupHandleReadyToOrder.<>c__DisplayClass3_0 displayClass)
			{
				displayClass.has_instant_order = this.has_instant_order;
				displayClass.ecb = this.ecb;
				displayClass.starter_count = this.starter_count;
				displayClass.side_count = this.side_count;
			}

			// Token: 0x06000CE2 RID: 3298 RVA: 0x000378CC File Offset: 0x00035ACC
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				GroupHandleReadyToOrder.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000CE3 RID: 3299 RVA: 0x00037910 File Offset: 0x00035B10
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref GroupHandleReadyToOrder.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					Entity entity = *runtimes.runtime_e.For(i);
					ref CPatience ptr = ref runtimes.runtime_patience.For(i);
					ref CGroupMealPhase ptr2 = ref runtimes.runtime_phase.For(i);
					ref CCustomerSettings ptr3 = ref runtimes.runtime_settings.For(i);
					DynamicBuffer<CGroupMember> dynamicBuffer = runtimes.runtime_group.For(i);
					this.OriginalLambdaBody(entity, ref ptr, in ptr2, in ptr3, in dynamicBuffer);
				}
			}

			// Token: 0x06000CE4 RID: 3300 RVA: 0x000379A9 File Offset: 0x00035BA9
			public void ScheduleTimeInitialize(GroupHandleReadyToOrder componentSystem, ref GroupHandleReadyToOrder.<>c__DisplayClass3_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
				this._ComponentDataFromEntity_CGroupPromptedForOrder_0 = componentSystem.GetComponentDataFromEntity<CGroupPromptedForOrder>(true);
			}

			// Token: 0x06000CE5 RID: 3301 RVA: 0x000379D0 File Offset: 0x00035BD0
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref GroupHandleReadyToOrder.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<GroupHandleReadyToOrder.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000C5E RID: 3166
			public bool has_instant_order;

			// Token: 0x04000C5F RID: 3167
			public EntityCommandBuffer ecb;

			// Token: 0x04000C60 RID: 3168
			public int starter_count;

			// Token: 0x04000C61 RID: 3169
			public int side_count;

			// Token: 0x04000C62 RID: 3170
			[NoAlias]
			[ReadOnly]
			private ComponentDataFromEntity<CGroupPromptedForOrder> _ComponentDataFromEntity_CGroupPromptedForOrder_0;

			// Token: 0x04000C63 RID: 3171
			private GroupHandleReadyToOrder.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000C64 RID: 3172
			[NativeDisableUnsafePtrRestriction]
			private unsafe GroupHandleReadyToOrder.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000C65 RID: 3173
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x02000487 RID: 1159
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000CE6 RID: 3302 RVA: 0x000379F4 File Offset: 0x00035BF4
				public void ScheduleTimeInitialize(GroupHandleReadyToOrder componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_patience.ScheduleTimeInitialize(componentSystem, false);
					this.forParameter_phase.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_settings.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_group.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x06000CE7 RID: 3303 RVA: 0x00037A44 File Offset: 0x00035C44
				public GroupHandleReadyToOrder.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new GroupHandleReadyToOrder.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_patience = this.forParameter_patience.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_phase = this.forParameter_phase.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_settings = this.forParameter_settings.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_group = this.forParameter_group.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000C66 RID: 3174
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000C67 RID: 3175
				private LambdaParameterValueProvider_IComponentData<CPatience> forParameter_patience;

				// Token: 0x04000C68 RID: 3176
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CGroupMealPhase> forParameter_phase;

				// Token: 0x04000C69 RID: 3177
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CCustomerSettings> forParameter_settings;

				// Token: 0x04000C6A RID: 3178
				[ReadOnly]
				private LambdaParameterValueProvider_DynamicBuffer<CGroupMember> forParameter_group;

				// Token: 0x02000488 RID: 1160
				public struct Runtimes
				{
					// Token: 0x04000C6B RID: 3179
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000C6C RID: 3180
					public LambdaParameterValueProvider_IComponentData<CPatience>.Runtime runtime_patience;

					// Token: 0x04000C6D RID: 3181
					public LambdaParameterValueProvider_IComponentData<CGroupMealPhase>.Runtime runtime_phase;

					// Token: 0x04000C6E RID: 3182
					public LambdaParameterValueProvider_IComponentData<CCustomerSettings>.Runtime runtime_settings;

					// Token: 0x04000C6F RID: 3183
					public LambdaParameterValueProvider_DynamicBuffer<CGroupMember>.Runtime runtime_group;
				}
			}
		}
	}
}
