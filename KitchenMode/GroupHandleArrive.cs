using System;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x02000464 RID: 1124
	[UpdateInGroup(typeof(UpdateCustomerStatesGroup))]
	public class GroupHandleArrive : GameSystemBase
	{
		// Token: 0x06000C7A RID: 3194 RVA: 0x000347D0 File Offset: 0x000329D0
		protected override void OnUpdate()
		{
			GroupHandleArrive.<>c__DisplayClass0_0 CS$<>8__locals1 = default(GroupHandleArrive.<>c__DisplayClass0_0);
			CS$<>8__locals1.ecb = base.GetCommandBuffer(ECB.StateChanges);
			CS$<>8__locals1.queue = base.GetBuffer<CQueue>(this._SingletonEntityQuery_SQueueMarker_7.GetSingletonEntity());
			ForEachLambdaJobDescription entities = base.Entities;
			GroupHandleArrive.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(GroupHandleArrive.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = GroupHandleArrive.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<GroupHandleArrive.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
		}

		// Token: 0x06000C7C RID: 3196 RVA: 0x000348AC File Offset: 0x00032AAC
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = GroupHandleArrive.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			GroupHandleArrive.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(GroupHandleArrive.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			this._SingletonEntityQuery_SQueueMarker_7 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadOnly<SQueueMarker>() });
		}

		// Token: 0x06000C7D RID: 3197 RVA: 0x00034914 File Offset: 0x00032B14
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadOnly<CGroupArrive>(),
				ComponentType.ReadOnly<CGroupMember>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x04000BAF RID: 2991
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000BB0 RID: 2992
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x04000BB1 RID: 2993
		[ReadOnly]
		private EntityQuery _SingletonEntityQuery_SQueueMarker_7;

		// Token: 0x02000466 RID: 1126
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000C80 RID: 3200 RVA: 0x0003499C File Offset: 0x00032B9C
			internal void OriginalLambdaBody(Entity e, in DynamicBuffer<CGroupMember> group)
			{
				this.ecb.RemoveComponent<CGroupArrive>(e);
				this.ecb.AddComponent<CQueuePosition>(e);
				this.ecb.AddComponent<CGroupQueue>(e);
				this.queue.Add(new CQueue
				{
					Member = e
				});
			}

			// Token: 0x06000C81 RID: 3201 RVA: 0x000349EA File Offset: 0x00032BEA
			public void ReadFromDisplayClass(ref GroupHandleArrive.<>c__DisplayClass0_0 displayClass)
			{
				this.ecb = displayClass.ecb;
				this.queue = displayClass.queue;
			}

			// Token: 0x06000C82 RID: 3202 RVA: 0x00034A04 File Offset: 0x00032C04
			public void WriteToDisplayClass(ref GroupHandleArrive.<>c__DisplayClass0_0 displayClass)
			{
				displayClass.ecb = this.ecb;
				displayClass.queue = this.queue;
			}

			// Token: 0x06000C83 RID: 3203 RVA: 0x00034A20 File Offset: 0x00032C20
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				GroupHandleArrive.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000C84 RID: 3204 RVA: 0x00034A64 File Offset: 0x00032C64
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref GroupHandleArrive.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					Entity entity = *runtimes.runtime_e.For(i);
					DynamicBuffer<CGroupMember> dynamicBuffer = runtimes.runtime_group.For(i);
					this.OriginalLambdaBody(entity, in dynamicBuffer);
				}
			}

			// Token: 0x06000C85 RID: 3205 RVA: 0x00034AD0 File Offset: 0x00032CD0
			public void ScheduleTimeInitialize(GroupHandleArrive componentSystem, ref GroupHandleArrive.<>c__DisplayClass0_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x06000C86 RID: 3206 RVA: 0x00034AE8 File Offset: 0x00032CE8
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref GroupHandleArrive.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<GroupHandleArrive.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000BB4 RID: 2996
			public EntityCommandBuffer ecb;

			// Token: 0x04000BB5 RID: 2997
			public DynamicBuffer<CQueue> queue;

			// Token: 0x04000BB6 RID: 2998
			private GroupHandleArrive.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000BB7 RID: 2999
			[NativeDisableUnsafePtrRestriction]
			private unsafe GroupHandleArrive.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000BB8 RID: 3000
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x02000467 RID: 1127
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000C87 RID: 3207 RVA: 0x00034B09 File Offset: 0x00032D09
				public void ScheduleTimeInitialize(GroupHandleArrive componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_group.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x06000C88 RID: 3208 RVA: 0x00034B28 File Offset: 0x00032D28
				public GroupHandleArrive.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new GroupHandleArrive.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_group = this.forParameter_group.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000BB9 RID: 3001
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000BBA RID: 3002
				[ReadOnly]
				private LambdaParameterValueProvider_DynamicBuffer<CGroupMember> forParameter_group;

				// Token: 0x02000468 RID: 1128
				public struct Runtimes
				{
					// Token: 0x04000BBB RID: 3003
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000BBC RID: 3004
					public LambdaParameterValueProvider_DynamicBuffer<CGroupMember>.Runtime runtime_group;
				}
			}
		}
	}
}
