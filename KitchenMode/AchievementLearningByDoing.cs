using System;
using KitchenData;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x02000020 RID: 32
	public class AchievementLearningByDoing : AchievementManager
	{
		// Token: 0x1700000C RID: 12
		// (get) Token: 0x0600004F RID: 79 RVA: 0x00002E00 File Offset: 0x00001000
		protected override string Identifier
		{
			get
			{
				return "LEARNING_BY_DOING";
			}
		}

		// Token: 0x06000050 RID: 80 RVA: 0x00002E08 File Offset: 0x00001008
		protected override void OnUpdate()
		{
			AchievementLearningByDoing.<>c__DisplayClass3_0 CS$<>8__locals1 = default(AchievementLearningByDoing.<>c__DisplayClass3_0);
			if (!base.Has<STutorialMarker>())
			{
				return;
			}
			CS$<>8__locals1.is_achieved = false;
			ForEachLambdaJobDescription entities = base.Entities;
			AchievementLearningByDoing.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(AchievementLearningByDoing.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = AchievementLearningByDoing.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<AchievementLearningByDoing.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
			base.EntityManager.DestroyEntity(this.Query);
			if (CS$<>8__locals1.is_achieved)
			{
				base.Unlock(null);
			}
		}

		// Token: 0x06000052 RID: 82 RVA: 0x00002EF4 File Offset: 0x000010F4
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = AchievementLearningByDoing.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			this.Query = this.<>OnUpdate_LambdaJob0_entityQuery;
			AchievementLearningByDoing.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(AchievementLearningByDoing.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000053 RID: 83 RVA: 0x00002F40 File Offset: 0x00001140
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadOnly<CAcceptedIntoBinEvent>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x0400003D RID: 61
		private EntityQuery Query;

		// Token: 0x0400003E RID: 62
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x0400003F RID: 63
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x02000022 RID: 34
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000056 RID: 86 RVA: 0x00002FA3 File Offset: 0x000011A3
			internal void OriginalLambdaBody(Entity e, in CAcceptedIntoBinEvent evt)
			{
				if (this.is_achieved)
				{
					return;
				}
				if (evt.ID == AssetReference.TutorialCookedFish)
				{
					this.is_achieved = true;
				}
			}

			// Token: 0x06000057 RID: 87 RVA: 0x00002FC2 File Offset: 0x000011C2
			public void ReadFromDisplayClass(ref AchievementLearningByDoing.<>c__DisplayClass3_0 displayClass)
			{
				this.is_achieved = displayClass.is_achieved;
			}

			// Token: 0x06000058 RID: 88 RVA: 0x00002FD0 File Offset: 0x000011D0
			public void WriteToDisplayClass(ref AchievementLearningByDoing.<>c__DisplayClass3_0 displayClass)
			{
				displayClass.is_achieved = this.is_achieved;
			}

			// Token: 0x06000059 RID: 89 RVA: 0x00002FE0 File Offset: 0x000011E0
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				AchievementLearningByDoing.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x0600005A RID: 90 RVA: 0x00003024 File Offset: 0x00001224
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref AchievementLearningByDoing.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_evt.For(i));
				}
			}

			// Token: 0x0600005B RID: 91 RVA: 0x00003088 File Offset: 0x00001288
			public void ScheduleTimeInitialize(AchievementLearningByDoing componentSystem, ref AchievementLearningByDoing.<>c__DisplayClass3_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x0600005C RID: 92 RVA: 0x000030A0 File Offset: 0x000012A0
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref AchievementLearningByDoing.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<AchievementLearningByDoing.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000041 RID: 65
			public bool is_achieved;

			// Token: 0x04000042 RID: 66
			private AchievementLearningByDoing.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000043 RID: 67
			[NativeDisableUnsafePtrRestriction]
			private unsafe AchievementLearningByDoing.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000044 RID: 68
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x02000023 RID: 35
			private struct LambdaParameterValueProviders
			{
				// Token: 0x0600005D RID: 93 RVA: 0x000030C1 File Offset: 0x000012C1
				public void ScheduleTimeInitialize(AchievementLearningByDoing componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_evt.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x0600005E RID: 94 RVA: 0x000030E0 File Offset: 0x000012E0
				public AchievementLearningByDoing.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new AchievementLearningByDoing.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_evt = this.forParameter_evt.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000045 RID: 69
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000046 RID: 70
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CAcceptedIntoBinEvent> forParameter_evt;

				// Token: 0x02000024 RID: 36
				public struct Runtimes
				{
					// Token: 0x04000047 RID: 71
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000048 RID: 72
					public LambdaParameterValueProvider_IComponentData<CAcceptedIntoBinEvent>.Runtime runtime_evt;
				}
			}
		}
	}
}
