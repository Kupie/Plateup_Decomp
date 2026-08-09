using System;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x02000548 RID: 1352
	[UpdateInGroup(typeof(DurationLocks))]
	public class LockDurationForSeeds : GameSystemBase
	{
		// Token: 0x06000F74 RID: 3956 RVA: 0x00041E74 File Offset: 0x00040074
		protected override void Initialise()
		{
			base.Initialise();
			base.RequireForUpdate(base.GetEntityQuery(new EntityQueryDesc[] { new QueryHelper().Any(new ComponentType[] { typeof(WaterSeed.CWaterSeedAfterDuration) }).Any(new ComponentType[] { typeof(PruneSeed.CPruneSeedAfterDuration) }).Any(new ComponentType[] { typeof(TurnPlantToCompost.CTurnPlantToCompostAfterDuration) })
				.Any(new ComponentType[] { typeof(AddCompostToSeed.CAddCompostAfterDuration) }) }));
		}

		// Token: 0x06000F75 RID: 3957 RVA: 0x00041F2C File Offset: 0x0004012C
		protected override void OnUpdate()
		{
			LockDurationForSeeds.<>c__DisplayClass1_0 CS$<>8__locals1 = default(LockDurationForSeeds.<>c__DisplayClass1_0);
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.can_water = base.GetOrDefault<SWaterLevel>().Water >= GreenhouseHelpers.PerWatering;
			CS$<>8__locals1.can_add_compost = base.GetOrDefault<SCompostLevel>().Compost >= GreenhouseHelpers.PerComposting;
			ForEachLambdaJobDescription entities = base.Entities;
			LockDurationForSeeds.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(LockDurationForSeeds.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = LockDurationForSeeds.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<LockDurationForSeeds.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
		}

		// Token: 0x06000F77 RID: 3959 RVA: 0x0004201C File Offset: 0x0004021C
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = LockDurationForSeeds.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			LockDurationForSeeds.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(LockDurationForSeeds.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000F78 RID: 3960 RVA: 0x00042054 File Offset: 0x00040254
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadWrite<CTakesDuration>(),
				ComponentType.ReadOnly<CItemHolder>()
			};
			entityQueryDesc.Any = new ComponentType[]
			{
				ComponentType.ReadWrite<WaterSeed.CWaterSeedAfterDuration>(),
				ComponentType.ReadWrite<PruneSeed.CPruneSeedAfterDuration>(),
				ComponentType.ReadWrite<AddCompostToSeed.CAddCompostAfterDuration>(),
				ComponentType.ReadWrite<TurnPlantToCompost.CTurnPlantToCompostAfterDuration>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x04000EBA RID: 3770
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000EBB RID: 3771
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x0200054A RID: 1354
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000F7B RID: 3963 RVA: 0x00042130 File Offset: 0x00040330
			internal void OriginalLambdaBody(Entity e, ref CTakesDuration duration, in CItemHolder held)
			{
				CSeedling cseedling;
				bool flag = this.<>4__this.Require<CSeedling>(held, out cseedling);
				CPlant cplant;
				bool flag2 = this.<>4__this.Require<CPlant>(held, out cplant);
				if (!flag && !flag2)
				{
					duration.IsLocked = true;
					return;
				}
				bool flag3 = false;
				if (flag && this.<>4__this.Has<WaterSeed.CWaterSeedAfterDuration>(e))
				{
					flag3 |= this.can_water;
				}
				if (flag && this.<>4__this.Has<PruneSeed.CPruneSeedAfterDuration>(e))
				{
					flag3 |= cseedling.Stage > 0;
				}
				if (flag && this.<>4__this.Has<AddCompostToSeed.CAddCompostAfterDuration>(e))
				{
					flag3 |= this.can_add_compost && !cseedling.HasCompost;
				}
				if (this.<>4__this.Has<TurnPlantToCompost.CTurnPlantToCompostAfterDuration>(e))
				{
					flag3 = true;
				}
				duration.IsLocked |= !flag3;
			}

			// Token: 0x06000F7C RID: 3964 RVA: 0x00042205 File Offset: 0x00040405
			public void ReadFromDisplayClass(ref LockDurationForSeeds.<>c__DisplayClass1_0 displayClass)
			{
				this.<>4__this = displayClass.<>4__this;
				this.can_water = displayClass.can_water;
				this.can_add_compost = displayClass.can_add_compost;
			}

			// Token: 0x06000F7D RID: 3965 RVA: 0x0004222B File Offset: 0x0004042B
			public void WriteToDisplayClass(ref LockDurationForSeeds.<>c__DisplayClass1_0 displayClass)
			{
				displayClass.<>4__this = this.<>4__this;
				displayClass.can_water = this.can_water;
				displayClass.can_add_compost = this.can_add_compost;
			}

			// Token: 0x06000F7E RID: 3966 RVA: 0x00042254 File Offset: 0x00040454
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				LockDurationForSeeds.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000F7F RID: 3967 RVA: 0x00042298 File Offset: 0x00040498
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref LockDurationForSeeds.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_duration.For(i), runtimes.runtime_held.For(i));
				}
			}

			// Token: 0x06000F80 RID: 3968 RVA: 0x0004230B File Offset: 0x0004050B
			public void ScheduleTimeInitialize(LockDurationForSeeds componentSystem, ref LockDurationForSeeds.<>c__DisplayClass1_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x06000F81 RID: 3969 RVA: 0x00042324 File Offset: 0x00040524
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref LockDurationForSeeds.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<LockDurationForSeeds.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000EBF RID: 3775
			public LockDurationForSeeds <>4__this;

			// Token: 0x04000EC0 RID: 3776
			public bool can_water;

			// Token: 0x04000EC1 RID: 3777
			public bool can_add_compost;

			// Token: 0x04000EC2 RID: 3778
			private LockDurationForSeeds.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000EC3 RID: 3779
			[NativeDisableUnsafePtrRestriction]
			private unsafe LockDurationForSeeds.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000EC4 RID: 3780
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x0200054B RID: 1355
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000F82 RID: 3970 RVA: 0x00042345 File Offset: 0x00040545
				public void ScheduleTimeInitialize(LockDurationForSeeds componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_duration.ScheduleTimeInitialize(componentSystem, false);
					this.forParameter_held.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x06000F83 RID: 3971 RVA: 0x00042370 File Offset: 0x00040570
				public LockDurationForSeeds.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new LockDurationForSeeds.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_duration = this.forParameter_duration.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_held = this.forParameter_held.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000EC5 RID: 3781
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000EC6 RID: 3782
				private LambdaParameterValueProvider_IComponentData<CTakesDuration> forParameter_duration;

				// Token: 0x04000EC7 RID: 3783
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CItemHolder> forParameter_held;

				// Token: 0x0200054C RID: 1356
				public struct Runtimes
				{
					// Token: 0x04000EC8 RID: 3784
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000EC9 RID: 3785
					public LambdaParameterValueProvider_IComponentData<CTakesDuration>.Runtime runtime_duration;

					// Token: 0x04000ECA RID: 3786
					public LambdaParameterValueProvider_IComponentData<CItemHolder>.Runtime runtime_held;
				}
			}
		}
	}
}
