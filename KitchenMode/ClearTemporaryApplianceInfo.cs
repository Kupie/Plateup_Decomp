using System;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x02000593 RID: 1427
	public class ClearTemporaryApplianceInfo : GenericSystemBase
	{
		// Token: 0x06000FF4 RID: 4084 RVA: 0x00043E48 File Offset: 0x00042048
		protected override void OnUpdate()
		{
			ClearTemporaryApplianceInfo.<>c__DisplayClass0_0 CS$<>8__locals1 = default(ClearTemporaryApplianceInfo.<>c__DisplayClass0_0);
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.ecb = base.GetCommandBuffer(ECB.End);
			CS$<>8__locals1.dt = base.Time.DeltaTime;
			ForEachLambdaJobDescription entities = base.Entities;
			ClearTemporaryApplianceInfo.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(ClearTemporaryApplianceInfo.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = ClearTemporaryApplianceInfo.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<ClearTemporaryApplianceInfo.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
		}

		// Token: 0x06000FF6 RID: 4086 RVA: 0x00043F18 File Offset: 0x00042118
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = ClearTemporaryApplianceInfo.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			ClearTemporaryApplianceInfo.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(ClearTemporaryApplianceInfo.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000FF7 RID: 4087 RVA: 0x00043F50 File Offset: 0x00042150
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadOnly<CShowApplianceInfo>(),
				ComponentType.ReadWrite<CTemporaryApplianceInfo>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x04000F76 RID: 3958
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000F77 RID: 3959
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x02000595 RID: 1429
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000FFA RID: 4090 RVA: 0x00043FD8 File Offset: 0x000421D8
			internal void OriginalLambdaBody(Entity entity, int entityInQueryIndex, ref CTemporaryApplianceInfo lifetime)
			{
				Entity entity2 = entity;
				CHeldBy cheldBy;
				if (this.<>4__this.Require<CHeldBy>(entity, out cheldBy))
				{
					entity2 = cheldBy;
				}
				CAttemptingInteraction cattemptingInteraction;
				if (this.<>4__this.Has<CBeingLookedAt>(entity2) && this.<>4__this.Require<CAttemptingInteraction>(lifetime.Interactor, out cattemptingInteraction) && cattemptingInteraction.Target == entity2)
				{
					lifetime.RemainingLifetime = 0.2f;
					return;
				}
				lifetime.RemainingLifetime -= this.dt;
				if (lifetime.RemainingLifetime < 0f)
				{
					this.ecb.RemoveComponent<CHasIndicator>(entity);
					this.ecb.RemoveComponent<CTemporaryApplianceInfo>(entity);
					this.ecb.RemoveComponent<CShowApplianceInfo>(entity);
				}
			}

			// Token: 0x06000FFB RID: 4091 RVA: 0x0004407C File Offset: 0x0004227C
			public void ReadFromDisplayClass(ref ClearTemporaryApplianceInfo.<>c__DisplayClass0_0 displayClass)
			{
				this.<>4__this = displayClass.<>4__this;
				this.dt = displayClass.dt;
				this.ecb = displayClass.ecb;
			}

			// Token: 0x06000FFC RID: 4092 RVA: 0x000440A2 File Offset: 0x000422A2
			public void WriteToDisplayClass(ref ClearTemporaryApplianceInfo.<>c__DisplayClass0_0 displayClass)
			{
				displayClass.<>4__this = this.<>4__this;
				displayClass.dt = this.dt;
				displayClass.ecb = this.ecb;
			}

			// Token: 0x06000FFD RID: 4093 RVA: 0x000440C8 File Offset: 0x000422C8
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				ClearTemporaryApplianceInfo.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000FFE RID: 4094 RVA: 0x0004410C File Offset: 0x0004230C
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref ClearTemporaryApplianceInfo.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_entity.For(i), runtimes.runtime_entityInQueryIndex.For(i), runtimes.runtime_lifetime.For(i));
				}
			}

			// Token: 0x06000FFF RID: 4095 RVA: 0x0004417F File Offset: 0x0004237F
			public void ScheduleTimeInitialize(ClearTemporaryApplianceInfo componentSystem, ref ClearTemporaryApplianceInfo.<>c__DisplayClass0_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x06001000 RID: 4096 RVA: 0x00044198 File Offset: 0x00042398
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref ClearTemporaryApplianceInfo.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<ClearTemporaryApplianceInfo.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000F7B RID: 3963
			public ClearTemporaryApplianceInfo <>4__this;

			// Token: 0x04000F7C RID: 3964
			public float dt;

			// Token: 0x04000F7D RID: 3965
			public EntityCommandBuffer ecb;

			// Token: 0x04000F7E RID: 3966
			private ClearTemporaryApplianceInfo.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000F7F RID: 3967
			[NativeDisableUnsafePtrRestriction]
			private unsafe ClearTemporaryApplianceInfo.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000F80 RID: 3968
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x02000596 RID: 1430
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06001001 RID: 4097 RVA: 0x000441B9 File Offset: 0x000423B9
				public void ScheduleTimeInitialize(ClearTemporaryApplianceInfo componentSystem)
				{
					this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_entityInQueryIndex.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_lifetime.ScheduleTimeInitialize(componentSystem, false);
				}

				// Token: 0x06001002 RID: 4098 RVA: 0x000441E4 File Offset: 0x000423E4
				public ClearTemporaryApplianceInfo.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new ClearTemporaryApplianceInfo.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_entityInQueryIndex = this.forParameter_entityInQueryIndex.PrepareToExecuteOnEntitiesIn(ref p0, p1, p2),
						runtime_lifetime = this.forParameter_lifetime.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000F81 RID: 3969
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_entity;

				// Token: 0x04000F82 RID: 3970
				[ReadOnly]
				private LambdaParameterValueProvider_EntityInQueryIndex forParameter_entityInQueryIndex;

				// Token: 0x04000F83 RID: 3971
				private LambdaParameterValueProvider_IComponentData<CTemporaryApplianceInfo> forParameter_lifetime;

				// Token: 0x02000597 RID: 1431
				public struct Runtimes
				{
					// Token: 0x04000F84 RID: 3972
					public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

					// Token: 0x04000F85 RID: 3973
					public LambdaParameterValueProvider_EntityInQueryIndex.Runtime runtime_entityInQueryIndex;

					// Token: 0x04000F86 RID: 3974
					public LambdaParameterValueProvider_IComponentData<CTemporaryApplianceInfo>.Runtime runtime_lifetime;
				}
			}
		}
	}
}
