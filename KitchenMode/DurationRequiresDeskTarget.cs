using System;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x02000241 RID: 577
	[UpdateInGroup(typeof(DurationLocks))]
	public class DurationRequiresDeskTarget : GameSystemBase
	{
		// Token: 0x06000622 RID: 1570 RVA: 0x00019B44 File Offset: 0x00017D44
		protected override void OnUpdate()
		{
			ForEachLambdaJobDescription entities = base.Entities;
			DurationRequiresDeskTarget.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(DurationRequiresDeskTarget.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = DurationRequiresDeskTarget.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<DurationRequiresDeskTarget.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
		}

		// Token: 0x06000624 RID: 1572 RVA: 0x00019BC4 File Offset: 0x00017DC4
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = DurationRequiresDeskTarget.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			DurationRequiresDeskTarget.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(DurationRequiresDeskTarget.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000625 RID: 1573 RVA: 0x00019BFC File Offset: 0x00017DFC
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadOnly<CDurationRequiresDeskTarget>(),
				ComponentType.ReadWrite<CTakesDuration>(),
				ComponentType.ReadOnly<CDeskTarget>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x0400055B RID: 1371
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x0400055C RID: 1372
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x02000243 RID: 579
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000629 RID: 1577 RVA: 0x00019CA0 File Offset: 0x00017EA0
			internal void OriginalLambdaBody(Entity e, ref CTakesDuration duration, in CDeskTarget target)
			{
				if (target.Target == default(Entity))
				{
					duration.IsLocked = true;
				}
			}

			// Token: 0x0600062A RID: 1578 RVA: 0x00019CCC File Offset: 0x00017ECC
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				DurationRequiresDeskTarget.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x0600062B RID: 1579 RVA: 0x00019D10 File Offset: 0x00017F10
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref DurationRequiresDeskTarget.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_duration.For(i), runtimes.runtime_target.For(i));
				}
			}

			// Token: 0x0600062C RID: 1580 RVA: 0x00019D83 File Offset: 0x00017F83
			public void ScheduleTimeInitialize(DurationRequiresDeskTarget componentSystem)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
			}

			// Token: 0x0600062D RID: 1581 RVA: 0x00019D94 File Offset: 0x00017F94
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref DurationRequiresDeskTarget.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<DurationRequiresDeskTarget.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x0400055F RID: 1375
			private DurationRequiresDeskTarget.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000560 RID: 1376
			[NativeDisableUnsafePtrRestriction]
			private unsafe DurationRequiresDeskTarget.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000561 RID: 1377
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x02000244 RID: 580
			private struct LambdaParameterValueProviders
			{
				// Token: 0x0600062E RID: 1582 RVA: 0x00019DB5 File Offset: 0x00017FB5
				public void ScheduleTimeInitialize(DurationRequiresDeskTarget componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_duration.ScheduleTimeInitialize(componentSystem, false);
					this.forParameter_target.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x0600062F RID: 1583 RVA: 0x00019DE0 File Offset: 0x00017FE0
				public DurationRequiresDeskTarget.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new DurationRequiresDeskTarget.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_duration = this.forParameter_duration.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_target = this.forParameter_target.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000562 RID: 1378
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000563 RID: 1379
				private LambdaParameterValueProvider_IComponentData<CTakesDuration> forParameter_duration;

				// Token: 0x04000564 RID: 1380
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CDeskTarget> forParameter_target;

				// Token: 0x02000245 RID: 581
				public struct Runtimes
				{
					// Token: 0x04000565 RID: 1381
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000566 RID: 1382
					public LambdaParameterValueProvider_IComponentData<CTakesDuration>.Runtime runtime_duration;

					// Token: 0x04000567 RID: 1383
					public LambdaParameterValueProvider_IComponentData<CDeskTarget>.Runtime runtime_target;
				}
			}
		}
	}
}
