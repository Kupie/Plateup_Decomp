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
	// Token: 0x0200047F RID: 1151
	[UpdateInGroup(typeof(UpdateCustomerStatesGroup))]
	public class GroupHandleGoingToTable : GameSystemBase
	{
		// Token: 0x06000CC8 RID: 3272 RVA: 0x00036ED3 File Offset: 0x000350D3
		protected override void Initialise()
		{
			base.Initialise();
			base.RequireForUpdate(base.GetEntityQuery(new ComponentType[] { typeof(CGroupGoingToTable) }));
		}

		// Token: 0x06000CC9 RID: 3273 RVA: 0x00036F04 File Offset: 0x00035104
		protected override void OnUpdate()
		{
			GroupHandleGoingToTable.<>c__DisplayClass1_0 CS$<>8__locals1 = default(GroupHandleGoingToTable.<>c__DisplayClass1_0);
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.ecb = base.GetCommandBuffer(ECB.StateChanges);
			ForEachLambdaJobDescription entities = base.Entities;
			GroupHandleGoingToTable.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(GroupHandleGoingToTable.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = GroupHandleGoingToTable.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<GroupHandleGoingToTable.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
		}

		// Token: 0x06000CCB RID: 3275 RVA: 0x00036FC0 File Offset: 0x000351C0
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = GroupHandleGoingToTable.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			GroupHandleGoingToTable.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(GroupHandleGoingToTable.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000CCC RID: 3276 RVA: 0x00036FF8 File Offset: 0x000351F8
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadOnly<CGroupGoingToTable>(),
				ComponentType.ReadWrite<CPatience>(),
				ComponentType.ReadOnly<CCustomerSettings>(),
				ComponentType.ReadOnly<CAssignedTable>(),
				ComponentType.ReadOnly<CGroupMember>()
			};
			entityQueryDesc.None = new ComponentType[] { ComponentType.ReadWrite<CUpdateGroupInstruction>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x04000C40 RID: 3136
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000C41 RID: 3137
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x02000481 RID: 1153
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000CCF RID: 3279 RVA: 0x000370D4 File Offset: 0x000352D4
			internal void OriginalLambdaBody(Entity e, ref CPatience patience, in CCustomerSettings settings, in CAssignedTable table, in DynamicBuffer<CGroupMember> group)
			{
				bool flag = false;
				int num = 0;
				for (;;)
				{
					int num2 = num;
					DynamicBuffer<CGroupMember> dynamicBuffer = group;
					if (num2 >= dynamicBuffer.Length)
					{
						goto Block_3;
					}
					dynamicBuffer = group;
					CGroupMember cgroupMember = dynamicBuffer[num];
					if (!this._ComponentDataFromEntity_CMoveToLocation_0.HasComponent(cgroupMember))
					{
						break;
					}
					CMoveToLocation cmoveToLocation = this._ComponentDataFromEntity_CMoveToLocation_0[cgroupMember];
					CPosition cposition = this._ComponentDataFromEntity_CPosition_1[cgroupMember];
					if (Vector3.Magnitude(cmoveToLocation - cposition) > 1f)
					{
						flag = true;
					}
					num++;
				}
				return;
				Block_3:
				if (flag)
				{
					return;
				}
				if (!this._ComponentDataFromEntity_CTableSet_2[table].IsWaitingTable)
				{
					CCustomerSettings ccustomerSettings = settings;
					patience = ccustomerSettings.NewPhase(PatienceReason.Thinking);
					this.ecb.AddComponent<CGroupChoosingOrder>(e);
				}
				else
				{
					CCustomerSettings ccustomerSettings = settings;
					patience = ccustomerSettings.NewPhase(PatienceReason.Seating);
					this.ecb.AddComponent<CGroupAtWaitingTable>(e);
				}
				this.ecb.RemoveComponent<CGroupGoingToTable>(e);
				this.ecb.AddComponent<CGroupStateChanged>(e);
			}

			// Token: 0x06000CD0 RID: 3280 RVA: 0x000371EC File Offset: 0x000353EC
			public void ReadFromDisplayClass(ref GroupHandleGoingToTable.<>c__DisplayClass1_0 displayClass)
			{
				this.ecb = displayClass.ecb;
			}

			// Token: 0x06000CD1 RID: 3281 RVA: 0x000371FA File Offset: 0x000353FA
			public void WriteToDisplayClass(ref GroupHandleGoingToTable.<>c__DisplayClass1_0 displayClass)
			{
				displayClass.ecb = this.ecb;
			}

			// Token: 0x06000CD2 RID: 3282 RVA: 0x00037208 File Offset: 0x00035408
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				GroupHandleGoingToTable.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000CD3 RID: 3283 RVA: 0x0003724C File Offset: 0x0003544C
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref GroupHandleGoingToTable.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					Entity entity = *runtimes.runtime_e.For(i);
					ref CPatience ptr = ref runtimes.runtime_patience.For(i);
					ref CCustomerSettings ptr2 = ref runtimes.runtime_settings.For(i);
					ref CAssignedTable ptr3 = ref runtimes.runtime_table.For(i);
					DynamicBuffer<CGroupMember> dynamicBuffer = runtimes.runtime_group.For(i);
					this.OriginalLambdaBody(entity, ref ptr, in ptr2, in ptr3, in dynamicBuffer);
				}
			}

			// Token: 0x06000CD4 RID: 3284 RVA: 0x000372E5 File Offset: 0x000354E5
			public void ScheduleTimeInitialize(GroupHandleGoingToTable componentSystem, ref GroupHandleGoingToTable.<>c__DisplayClass1_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
				this._ComponentDataFromEntity_CMoveToLocation_0 = componentSystem.GetComponentDataFromEntity<CMoveToLocation>(true);
				this._ComponentDataFromEntity_CPosition_1 = componentSystem.GetComponentDataFromEntity<CPosition>(true);
				this._ComponentDataFromEntity_CTableSet_2 = componentSystem.GetComponentDataFromEntity<CTableSet>(true);
			}

			// Token: 0x06000CD5 RID: 3285 RVA: 0x00037324 File Offset: 0x00035524
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref GroupHandleGoingToTable.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<GroupHandleGoingToTable.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000C44 RID: 3140
			public EntityCommandBuffer ecb;

			// Token: 0x04000C45 RID: 3141
			[ReadOnly]
			[NoAlias]
			private ComponentDataFromEntity<CMoveToLocation> _ComponentDataFromEntity_CMoveToLocation_0;

			// Token: 0x04000C46 RID: 3142
			[NoAlias]
			[ReadOnly]
			private ComponentDataFromEntity<CPosition> _ComponentDataFromEntity_CPosition_1;

			// Token: 0x04000C47 RID: 3143
			[ReadOnly]
			[NoAlias]
			private ComponentDataFromEntity<CTableSet> _ComponentDataFromEntity_CTableSet_2;

			// Token: 0x04000C48 RID: 3144
			private GroupHandleGoingToTable.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000C49 RID: 3145
			[NativeDisableUnsafePtrRestriction]
			private unsafe GroupHandleGoingToTable.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000C4A RID: 3146
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x02000482 RID: 1154
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000CD6 RID: 3286 RVA: 0x00037348 File Offset: 0x00035548
				public void ScheduleTimeInitialize(GroupHandleGoingToTable componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_patience.ScheduleTimeInitialize(componentSystem, false);
					this.forParameter_settings.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_table.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_group.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x06000CD7 RID: 3287 RVA: 0x00037398 File Offset: 0x00035598
				public GroupHandleGoingToTable.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new GroupHandleGoingToTable.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_patience = this.forParameter_patience.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_settings = this.forParameter_settings.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_table = this.forParameter_table.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_group = this.forParameter_group.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000C4B RID: 3147
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000C4C RID: 3148
				private LambdaParameterValueProvider_IComponentData<CPatience> forParameter_patience;

				// Token: 0x04000C4D RID: 3149
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CCustomerSettings> forParameter_settings;

				// Token: 0x04000C4E RID: 3150
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CAssignedTable> forParameter_table;

				// Token: 0x04000C4F RID: 3151
				[ReadOnly]
				private LambdaParameterValueProvider_DynamicBuffer<CGroupMember> forParameter_group;

				// Token: 0x02000483 RID: 1155
				public struct Runtimes
				{
					// Token: 0x04000C50 RID: 3152
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000C51 RID: 3153
					public LambdaParameterValueProvider_IComponentData<CPatience>.Runtime runtime_patience;

					// Token: 0x04000C52 RID: 3154
					public LambdaParameterValueProvider_IComponentData<CCustomerSettings>.Runtime runtime_settings;

					// Token: 0x04000C53 RID: 3155
					public LambdaParameterValueProvider_IComponentData<CAssignedTable>.Runtime runtime_table;

					// Token: 0x04000C54 RID: 3156
					public LambdaParameterValueProvider_DynamicBuffer<CGroupMember>.Runtime runtime_group;
				}
			}
		}
	}
}
