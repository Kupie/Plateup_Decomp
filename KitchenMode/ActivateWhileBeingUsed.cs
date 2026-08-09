using System;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x02000180 RID: 384
	[UpdateInGroup(typeof(ActivateEffectsGroup))]
	public class ActivateWhileBeingUsed : GameSystemBase
	{
		// Token: 0x060003CF RID: 975 RVA: 0x000110F4 File Offset: 0x0000F2F4
		protected override void OnUpdate()
		{
			ForEachLambdaJobDescription entities = base.Entities;
			ActivateWhileBeingUsed.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(ActivateWhileBeingUsed.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = ActivateWhileBeingUsed.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<ActivateWhileBeingUsed.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
		}

		// Token: 0x060003D1 RID: 977 RVA: 0x00011174 File Offset: 0x0000F374
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = ActivateWhileBeingUsed.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			ActivateWhileBeingUsed.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(ActivateWhileBeingUsed.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x060003D2 RID: 978 RVA: 0x000111AC File Offset: 0x0000F3AC
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadWrite<CAppliesEffect>(),
				ComponentType.ReadOnly<CEffectWhileBeingUsed>(),
				ComponentType.ReadOnly<CBeingActedOnBy>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x04000364 RID: 868
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000365 RID: 869
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x02000182 RID: 386
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x060003D6 RID: 982 RVA: 0x00011250 File Offset: 0x0000F450
			internal void OriginalLambdaBody(Entity e, ref CAppliesEffect effect, in CEffectWhileBeingUsed effect_condition, in DynamicBuffer<CBeingActedOnBy> actors)
			{
				effect.IsActive = false;
				DynamicBuffer<CBeingActedOnBy> dynamicBuffer = actors;
				using (NativeArray<CBeingActedOnBy>.Enumerator enumerator = dynamicBuffer.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (!enumerator.Current.IsTransferOnly)
						{
							effect.IsActive = true;
							break;
						}
					}
				}
			}

			// Token: 0x060003D7 RID: 983 RVA: 0x000112B8 File Offset: 0x0000F4B8
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				ActivateWhileBeingUsed.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x060003D8 RID: 984 RVA: 0x000112FC File Offset: 0x0000F4FC
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref ActivateWhileBeingUsed.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					Entity entity = *runtimes.runtime_e.For(i);
					ref CAppliesEffect ptr = ref runtimes.runtime_effect.For(i);
					CEffectWhileBeingUsed ceffectWhileBeingUsed = runtimes.runtime_effect_condition.For(i);
					DynamicBuffer<CBeingActedOnBy> dynamicBuffer = runtimes.runtime_actors.For(i);
					this.OriginalLambdaBody(entity, ref ptr, in ceffectWhileBeingUsed, in dynamicBuffer);
				}
			}

			// Token: 0x060003D9 RID: 985 RVA: 0x0001138E File Offset: 0x0000F58E
			public void ScheduleTimeInitialize(ActivateWhileBeingUsed componentSystem)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
			}

			// Token: 0x060003DA RID: 986 RVA: 0x000113A0 File Offset: 0x0000F5A0
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref ActivateWhileBeingUsed.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<ActivateWhileBeingUsed.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000368 RID: 872
			private ActivateWhileBeingUsed.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000369 RID: 873
			[NativeDisableUnsafePtrRestriction]
			private unsafe ActivateWhileBeingUsed.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x0400036A RID: 874
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x02000183 RID: 387
			private struct LambdaParameterValueProviders
			{
				// Token: 0x060003DB RID: 987 RVA: 0x000113C1 File Offset: 0x0000F5C1
				public void ScheduleTimeInitialize(ActivateWhileBeingUsed componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_effect.ScheduleTimeInitialize(componentSystem, false);
					this.forParameter_effect_condition.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_actors.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x060003DC RID: 988 RVA: 0x000113F8 File Offset: 0x0000F5F8
				public ActivateWhileBeingUsed.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new ActivateWhileBeingUsed.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_effect = this.forParameter_effect.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_effect_condition = this.forParameter_effect_condition.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_actors = this.forParameter_actors.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x0400036B RID: 875
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x0400036C RID: 876
				private LambdaParameterValueProvider_IComponentData<CAppliesEffect> forParameter_effect;

				// Token: 0x0400036D RID: 877
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData_Tag<CEffectWhileBeingUsed> forParameter_effect_condition;

				// Token: 0x0400036E RID: 878
				[ReadOnly]
				private LambdaParameterValueProvider_DynamicBuffer<CBeingActedOnBy> forParameter_actors;

				// Token: 0x02000184 RID: 388
				public struct Runtimes
				{
					// Token: 0x0400036F RID: 879
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000370 RID: 880
					public LambdaParameterValueProvider_IComponentData<CAppliesEffect>.Runtime runtime_effect;

					// Token: 0x04000371 RID: 881
					public LambdaParameterValueProvider_IComponentData_Tag<CEffectWhileBeingUsed>.Runtime runtime_effect_condition;

					// Token: 0x04000372 RID: 882
					public LambdaParameterValueProvider_DynamicBuffer<CBeingActedOnBy>.Runtime runtime_actors;
				}
			}
		}
	}
}
