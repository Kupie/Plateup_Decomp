using System;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x020006C2 RID: 1730
	public class CommitCompletedGroups : GenericSystemBase
	{
		// Token: 0x0600136F RID: 4975 RVA: 0x000538B0 File Offset: 0x00051AB0
		public static void AddEvent(EntityContext ctx, Entity group, int identifier, int amount)
		{
			Entity entity = MoneyTracker.AddEvent(ctx, identifier, amount);
			ctx.Set<CEventDependsOnGroup>(entity, new CEventDependsOnGroup
			{
				Group = group
			});
		}

		// Token: 0x06001370 RID: 4976 RVA: 0x000538E0 File Offset: 0x00051AE0
		public static void CommitGroup(EntityContext ctx, Entity group, bool is_failure = false)
		{
			Entity entity = ctx.CreateEntity();
			ctx.Set<CGroupCompleteEvent>(entity, new CGroupCompleteEvent
			{
				Group = group,
				IsFailure = is_failure
			});
		}

		// Token: 0x06001371 RID: 4977 RVA: 0x00053916 File Offset: 0x00051B16
		protected override void Initialise()
		{
			base.Initialise();
			this.CompletedGroups = base.GetEntityQuery(new ComponentType[] { typeof(CGroupCompleteEvent) });
			base.RequireForUpdate(this.CompletedGroups);
		}

		// Token: 0x06001372 RID: 4978 RVA: 0x00053954 File Offset: 0x00051B54
		protected override void OnUpdate()
		{
			CommitCompletedGroups.<>c__DisplayClass4_0 CS$<>8__locals1 = default(CommitCompletedGroups.<>c__DisplayClass4_0);
			CS$<>8__locals1.completed = this.CompletedGroups.ToComponentDataArray<CGroupCompleteEvent>(Allocator.TempJob);
			try
			{
				CS$<>8__locals1.ecb = base.GetCommandBuffer(ECB.End);
				ForEachLambdaJobDescription entities = base.Entities;
				CommitCompletedGroups.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(CommitCompletedGroups.<>c__DisplayClass_OnUpdate_LambdaJob0);
				<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = CommitCompletedGroups.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
				this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<CommitCompletedGroups.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
				}
				finally
				{
					this.<>OnUpdate_LambdaJob0_profilerMarker.End();
				}
				<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
				base.EntityManager.DestroyEntity(this.CompletedGroups);
			}
			finally
			{
				((IDisposable)CS$<>8__locals1.completed).Dispose();
			}
		}

		// Token: 0x06001374 RID: 4980 RVA: 0x00053A60 File Offset: 0x00051C60
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = CommitCompletedGroups.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			CommitCompletedGroups.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(CommitCompletedGroups.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06001375 RID: 4981 RVA: 0x00053A98 File Offset: 0x00051C98
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadOnly<CEventDependsOnGroup>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x04001348 RID: 4936
		private EntityQuery CompletedGroups;

		// Token: 0x04001349 RID: 4937
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x0400134A RID: 4938
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x020006C4 RID: 1732
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06001378 RID: 4984 RVA: 0x00053B10 File Offset: 0x00051D10
			internal void OriginalLambdaBody(Entity e, in CEventDependsOnGroup evt)
			{
				foreach (CGroupCompleteEvent cgroupCompleteEvent in this.completed)
				{
					if (cgroupCompleteEvent.Group == evt.Group)
					{
						if (cgroupCompleteEvent.IsFailure)
						{
							this.ecb.DestroyEntity(e);
						}
						else
						{
							this.ecb.RemoveComponent<CEventDependsOnGroup>(e);
						}
					}
				}
			}

			// Token: 0x06001379 RID: 4985 RVA: 0x00053B94 File Offset: 0x00051D94
			public void ReadFromDisplayClass(ref CommitCompletedGroups.<>c__DisplayClass4_0 displayClass)
			{
				this.completed = displayClass.completed;
				this.ecb = displayClass.ecb;
			}

			// Token: 0x0600137A RID: 4986 RVA: 0x00053BAE File Offset: 0x00051DAE
			public void WriteToDisplayClass(ref CommitCompletedGroups.<>c__DisplayClass4_0 displayClass)
			{
				displayClass.completed = this.completed;
				displayClass.ecb = this.ecb;
			}

			// Token: 0x0600137B RID: 4987 RVA: 0x00053BC8 File Offset: 0x00051DC8
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				CommitCompletedGroups.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x0600137C RID: 4988 RVA: 0x00053C0C File Offset: 0x00051E0C
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref CommitCompletedGroups.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_evt.For(i));
				}
			}

			// Token: 0x0600137D RID: 4989 RVA: 0x00053C70 File Offset: 0x00051E70
			public void ScheduleTimeInitialize(CommitCompletedGroups componentSystem, ref CommitCompletedGroups.<>c__DisplayClass4_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x0600137E RID: 4990 RVA: 0x00053C88 File Offset: 0x00051E88
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref CommitCompletedGroups.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<CommitCompletedGroups.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x0400134D RID: 4941
			public NativeArray<CGroupCompleteEvent> completed;

			// Token: 0x0400134E RID: 4942
			public EntityCommandBuffer ecb;

			// Token: 0x0400134F RID: 4943
			private CommitCompletedGroups.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04001350 RID: 4944
			[NativeDisableUnsafePtrRestriction]
			private unsafe CommitCompletedGroups.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04001351 RID: 4945
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x020006C5 RID: 1733
			private struct LambdaParameterValueProviders
			{
				// Token: 0x0600137F RID: 4991 RVA: 0x00053CA9 File Offset: 0x00051EA9
				public void ScheduleTimeInitialize(CommitCompletedGroups componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_evt.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x06001380 RID: 4992 RVA: 0x00053CC8 File Offset: 0x00051EC8
				public CommitCompletedGroups.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new CommitCompletedGroups.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_evt = this.forParameter_evt.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04001352 RID: 4946
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04001353 RID: 4947
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CEventDependsOnGroup> forParameter_evt;

				// Token: 0x020006C6 RID: 1734
				public struct Runtimes
				{
					// Token: 0x04001354 RID: 4948
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04001355 RID: 4949
					public LambdaParameterValueProvider_IComponentData<CEventDependsOnGroup>.Runtime runtime_evt;
				}
			}
		}
	}
}
