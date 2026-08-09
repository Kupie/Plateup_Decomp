using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000489 RID: 1161
	[UpdateInGroup(typeof(UpdateCustomerStatesGroup))]
	public class GroupHandleStartLeaving : GameSystemBase
	{
		// Token: 0x06000CE8 RID: 3304 RVA: 0x00037AC8 File Offset: 0x00035CC8
		protected override void OnUpdate()
		{
			GroupHandleStartLeaving.<>c__DisplayClass0_0 CS$<>8__locals1 = default(GroupHandleStartLeaving.<>c__DisplayClass0_0);
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.ecb = base.GetCommandBuffer(ECB.StateChanges);
			ForEachLambdaJobDescription entities = base.Entities;
			GroupHandleStartLeaving.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(GroupHandleStartLeaving.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = GroupHandleStartLeaving.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<GroupHandleStartLeaving.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
		}

		// Token: 0x06000CEA RID: 3306 RVA: 0x00037B84 File Offset: 0x00035D84
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = GroupHandleStartLeaving.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			GroupHandleStartLeaving.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(GroupHandleStartLeaving.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000CEB RID: 3307 RVA: 0x00037BBC File Offset: 0x00035DBC
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadOnly<CGroupStartLeaving>(),
				ComponentType.ReadOnly<CGroupMember>(),
				ComponentType.ReadOnly<CCustomerSettings>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x04000C70 RID: 3184
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000C71 RID: 3185
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x0200048B RID: 1163
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000CEE RID: 3310 RVA: 0x00037C54 File Offset: 0x00035E54
			internal void OriginalLambdaBody(Entity e, in DynamicBuffer<CGroupMember> members, in CCustomerSettings settings)
			{
				CAssignedTable cassignedTable;
				if (this.<>4__this.Require<CAssignedTable>(e, out cassignedTable) && cassignedTable.Table != default(Entity))
				{
					if (!this.<>4__this.Has<CTableSpawnDirt>(cassignedTable))
					{
						this.ecb.AddComponent<CTableSpawnDirt>(cassignedTable);
					}
					bool flag = false;
					DynamicBuffer<CGroupMember> dynamicBuffer = members;
					foreach (CGroupMember cgroupMember in dynamicBuffer)
					{
						flag |= this.<>4__this.Has<CCustomerHasLeftoversBag>(cgroupMember);
					}
					this.ecb.SetComponent<CTableSpawnDirt>(cassignedTable, new CTableSpawnDirt
					{
						ReuseConsumables = (global::UnityEngine.Random.value < settings.Ordering.ConsumableReuseChance),
						BlockExtendedDirt = flag
					});
					this.ecb.RemoveComponent<CAssignedTable>(e);
					this.ecb.RemoveComponent<COccupiedByGroup>(cassignedTable);
				}
				CAssignedMenu cassignedMenu;
				if (this.<>4__this.Require<CAssignedMenu>(e, out cassignedMenu) && cassignedMenu.Menu != default(Entity))
				{
					this.ecb.RemoveComponent<CAssignedMenu>(e);
					this.ecb.RemoveComponent<COccupiedByGroup>(cassignedMenu.Menu);
				}
				CAssignedStand cassignedStand;
				if (this.<>4__this.Require<CAssignedStand>(e, out cassignedStand) && cassignedStand.Stand != default(Entity))
				{
					this.ecb.RemoveComponent<CAssignedStand>(e);
					this.ecb.RemoveComponent<COccupiedByGroup>(cassignedStand.Stand);
				}
				if (this._ComponentDataFromEntity_CGroupAwaitingOrder_0.HasComponent(e))
				{
					this.ecb.RemoveComponent<CGroupAwaitingOrder>(e);
				}
				if (this._ComponentDataFromEntity_CGroupReadyToOrder_1.HasComponent(e))
				{
					this.ecb.RemoveComponent<CGroupReadyToOrder>(e);
				}
				if (this._ComponentDataFromEntity_CQueuePosition_2.HasComponent(e))
				{
					this.ecb.RemoveComponent<CQueuePosition>(e);
				}
				int num = 0;
				for (;;)
				{
					int num2 = num;
					DynamicBuffer<CGroupMember> dynamicBuffer = members;
					if (num2 >= dynamicBuffer.Length)
					{
						break;
					}
					dynamicBuffer = members;
					CGroupMember cgroupMember2 = dynamicBuffer[num];
					if (this._ComponentDataFromEntity_CMoveToLocation_3.HasComponent(cgroupMember2))
					{
						this.ecb.RemoveComponent<CMoveToLocation>(cgroupMember2);
						this.ecb.AddComponent<CCustomerLeaving>(cgroupMember2);
					}
					num++;
				}
				Entity entity = this.ecb.CreateEntity();
				this.ecb.AddComponent<CGroupServedEvent>(entity);
				this.ecb.RemoveComponent<CGroupStartLeaving>(e);
				this.ecb.AddComponent<CGroupLeaving>(e);
				this.ecb.AddComponent<CGroupStateChanged>(e);
			}

			// Token: 0x06000CEF RID: 3311 RVA: 0x00037EEC File Offset: 0x000360EC
			public void ReadFromDisplayClass(ref GroupHandleStartLeaving.<>c__DisplayClass0_0 displayClass)
			{
				this.<>4__this = displayClass.<>4__this;
				this.ecb = displayClass.ecb;
			}

			// Token: 0x06000CF0 RID: 3312 RVA: 0x00037F06 File Offset: 0x00036106
			public void WriteToDisplayClass(ref GroupHandleStartLeaving.<>c__DisplayClass0_0 displayClass)
			{
				displayClass.<>4__this = this.<>4__this;
				displayClass.ecb = this.ecb;
			}

			// Token: 0x06000CF1 RID: 3313 RVA: 0x00037F20 File Offset: 0x00036120
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				GroupHandleStartLeaving.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000CF2 RID: 3314 RVA: 0x00037F64 File Offset: 0x00036164
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref GroupHandleStartLeaving.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					Entity entity = *runtimes.runtime_e.For(i);
					DynamicBuffer<CGroupMember> dynamicBuffer = runtimes.runtime_members.For(i);
					this.OriginalLambdaBody(entity, in dynamicBuffer, runtimes.runtime_settings.For(i));
				}
			}

			// Token: 0x06000CF3 RID: 3315 RVA: 0x00037FE0 File Offset: 0x000361E0
			public void ScheduleTimeInitialize(GroupHandleStartLeaving componentSystem, ref GroupHandleStartLeaving.<>c__DisplayClass0_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
				this._ComponentDataFromEntity_CGroupAwaitingOrder_0 = componentSystem.GetComponentDataFromEntity<CGroupAwaitingOrder>(true);
				this._ComponentDataFromEntity_CGroupReadyToOrder_1 = componentSystem.GetComponentDataFromEntity<CGroupReadyToOrder>(true);
				this._ComponentDataFromEntity_CQueuePosition_2 = componentSystem.GetComponentDataFromEntity<CQueuePosition>(true);
				this._ComponentDataFromEntity_CMoveToLocation_3 = componentSystem.GetComponentDataFromEntity<CMoveToLocation>(true);
			}

			// Token: 0x06000CF4 RID: 3316 RVA: 0x00038038 File Offset: 0x00036238
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref GroupHandleStartLeaving.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<GroupHandleStartLeaving.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000C74 RID: 3188
			public GroupHandleStartLeaving <>4__this;

			// Token: 0x04000C75 RID: 3189
			public EntityCommandBuffer ecb;

			// Token: 0x04000C76 RID: 3190
			[ReadOnly]
			[NoAlias]
			private ComponentDataFromEntity<CGroupAwaitingOrder> _ComponentDataFromEntity_CGroupAwaitingOrder_0;

			// Token: 0x04000C77 RID: 3191
			[ReadOnly]
			[NoAlias]
			private ComponentDataFromEntity<CGroupReadyToOrder> _ComponentDataFromEntity_CGroupReadyToOrder_1;

			// Token: 0x04000C78 RID: 3192
			[NoAlias]
			[ReadOnly]
			private ComponentDataFromEntity<CQueuePosition> _ComponentDataFromEntity_CQueuePosition_2;

			// Token: 0x04000C79 RID: 3193
			[NoAlias]
			[ReadOnly]
			private ComponentDataFromEntity<CMoveToLocation> _ComponentDataFromEntity_CMoveToLocation_3;

			// Token: 0x04000C7A RID: 3194
			private GroupHandleStartLeaving.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000C7B RID: 3195
			[NativeDisableUnsafePtrRestriction]
			private unsafe GroupHandleStartLeaving.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000C7C RID: 3196
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x0200048C RID: 1164
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000CF5 RID: 3317 RVA: 0x00038059 File Offset: 0x00036259
				public void ScheduleTimeInitialize(GroupHandleStartLeaving componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_members.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_settings.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x06000CF6 RID: 3318 RVA: 0x00038084 File Offset: 0x00036284
				public GroupHandleStartLeaving.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new GroupHandleStartLeaving.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_members = this.forParameter_members.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_settings = this.forParameter_settings.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000C7D RID: 3197
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000C7E RID: 3198
				[ReadOnly]
				private LambdaParameterValueProvider_DynamicBuffer<CGroupMember> forParameter_members;

				// Token: 0x04000C7F RID: 3199
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CCustomerSettings> forParameter_settings;

				// Token: 0x0200048D RID: 1165
				public struct Runtimes
				{
					// Token: 0x04000C80 RID: 3200
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000C81 RID: 3201
					public LambdaParameterValueProvider_DynamicBuffer<CGroupMember>.Runtime runtime_members;

					// Token: 0x04000C82 RID: 3202
					public LambdaParameterValueProvider_IComponentData<CCustomerSettings>.Runtime runtime_settings;
				}
			}
		}
	}
}
