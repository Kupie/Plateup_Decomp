using System;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x0200015E RID: 350
	[UpdateInGroup(typeof(DurationLocks))]
	public class LockDesksAtNight : NightSystem
	{
		// Token: 0x06000489 RID: 1161 RVA: 0x0001509C File Offset: 0x0001329C
		protected override void OnUpdate()
		{
			ForEachLambdaJobDescription entities = base.Entities;
			LockDesksAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(LockDesksAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = LockDesksAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<LockDesksAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
		}

		// Token: 0x0600048B RID: 1163 RVA: 0x0001511C File Offset: 0x0001331C
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = LockDesksAtNight.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			LockDesksAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(LockDesksAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x0600048C RID: 1164 RVA: 0x00015154 File Offset: 0x00013354
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadOnly<CRerollShopAfterDuration>(),
				ComponentType.ReadWrite<CTakesDuration>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x0400034B RID: 843
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x0400034C RID: 844
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x02000160 RID: 352
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000490 RID: 1168 RVA: 0x000151D3 File Offset: 0x000133D3
			internal void OriginalLambdaBody(Entity e, ref CTakesDuration duration)
			{
				duration.IsLocked = true;
			}

			// Token: 0x06000491 RID: 1169 RVA: 0x000151DC File Offset: 0x000133DC
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				LockDesksAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000492 RID: 1170 RVA: 0x00015220 File Offset: 0x00013420
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref LockDesksAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_duration.For(i));
				}
			}

			// Token: 0x06000493 RID: 1171 RVA: 0x00015284 File Offset: 0x00013484
			public void ScheduleTimeInitialize(LockDesksAtNight componentSystem)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
			}

			// Token: 0x06000494 RID: 1172 RVA: 0x00015298 File Offset: 0x00013498
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref LockDesksAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<LockDesksAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x0400034F RID: 847
			private LockDesksAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000350 RID: 848
			[NativeDisableUnsafePtrRestriction]
			private unsafe LockDesksAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000351 RID: 849
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x02000161 RID: 353
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000495 RID: 1173 RVA: 0x000152B9 File Offset: 0x000134B9
				public void ScheduleTimeInitialize(LockDesksAtNight componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_duration.ScheduleTimeInitialize(componentSystem, false);
				}

				// Token: 0x06000496 RID: 1174 RVA: 0x000152D8 File Offset: 0x000134D8
				public LockDesksAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new LockDesksAtNight.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_duration = this.forParameter_duration.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000352 RID: 850
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000353 RID: 851
				private LambdaParameterValueProvider_IComponentData<CTakesDuration> forParameter_duration;

				// Token: 0x02000162 RID: 354
				public struct Runtimes
				{
					// Token: 0x04000354 RID: 852
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000355 RID: 853
					public LambdaParameterValueProvider_IComponentData<CTakesDuration>.Runtime runtime_duration;
				}
			}
		}
	}
}
