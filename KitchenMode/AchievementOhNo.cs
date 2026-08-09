using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x02000025 RID: 37
	public class AchievementOhNo : AchievementManager
	{
		// Token: 0x1700000D RID: 13
		// (get) Token: 0x0600005F RID: 95 RVA: 0x00003125 File Offset: 0x00001325
		protected override string Identifier
		{
			get
			{
				return "OH_NO";
			}
		}

		// Token: 0x06000060 RID: 96 RVA: 0x0000312C File Offset: 0x0000132C
		protected override void OnUpdate()
		{
			AchievementOhNo.<>c__DisplayClass2_0 CS$<>8__locals1 = default(AchievementOhNo.<>c__DisplayClass2_0);
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.is_achieved = false;
			ForEachLambdaJobDescription entities = base.Entities;
			AchievementOhNo.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(AchievementOhNo.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = AchievementOhNo.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<AchievementOhNo.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
			if (CS$<>8__locals1.is_achieved)
			{
				base.Unlock(null);
			}
		}

		// Token: 0x06000062 RID: 98 RVA: 0x000031F4 File Offset: 0x000013F4
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = AchievementOhNo.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			AchievementOhNo.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(AchievementOhNo.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000063 RID: 99 RVA: 0x0000322C File Offset: 0x0000142C
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadOnly<CTablePlace>(),
				ComponentType.ReadOnly<COccupiedByGroup>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x04000049 RID: 73
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x0400004A RID: 74
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x02000027 RID: 39
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000066 RID: 102 RVA: 0x000032B4 File Offset: 0x000014B4
			internal void OriginalLambdaBody(Entity e, in DynamicBuffer<CTablePlace> places, in COccupiedByGroup group)
			{
				if (!this._ComponentDataFromEntity_CPatience_0.HasComponent(group))
				{
					return;
				}
				int num = 0;
				for (;;)
				{
					int num2 = num;
					DynamicBuffer<CTablePlace> dynamicBuffer = places;
					if (num2 >= dynamicBuffer.Length)
					{
						break;
					}
					dynamicBuffer = places;
					CTablePlace ctablePlace = dynamicBuffer[num];
					if (this._ComponentDataFromEntity_CIsOnFire_1.HasComponent(ctablePlace.Chair))
					{
						this.is_achieved = true;
					}
					num++;
				}
			}

			// Token: 0x06000067 RID: 103 RVA: 0x0000331F File Offset: 0x0000151F
			public void ReadFromDisplayClass(ref AchievementOhNo.<>c__DisplayClass2_0 displayClass)
			{
				this.is_achieved = displayClass.is_achieved;
			}

			// Token: 0x06000068 RID: 104 RVA: 0x0000332D File Offset: 0x0000152D
			public void WriteToDisplayClass(ref AchievementOhNo.<>c__DisplayClass2_0 displayClass)
			{
				displayClass.is_achieved = this.is_achieved;
			}

			// Token: 0x06000069 RID: 105 RVA: 0x0000333C File Offset: 0x0000153C
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				AchievementOhNo.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x0600006A RID: 106 RVA: 0x00003380 File Offset: 0x00001580
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref AchievementOhNo.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					Entity entity = *runtimes.runtime_e.For(i);
					DynamicBuffer<CTablePlace> dynamicBuffer = runtimes.runtime_places.For(i);
					this.OriginalLambdaBody(entity, in dynamicBuffer, runtimes.runtime_group.For(i));
				}
			}

			// Token: 0x0600006B RID: 107 RVA: 0x000033FB File Offset: 0x000015FB
			public void ScheduleTimeInitialize(AchievementOhNo componentSystem, ref AchievementOhNo.<>c__DisplayClass2_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
				this._ComponentDataFromEntity_CPatience_0 = componentSystem.GetComponentDataFromEntity<CPatience>(true);
				this._ComponentDataFromEntity_CIsOnFire_1 = componentSystem.GetComponentDataFromEntity<CIsOnFire>(true);
			}

			// Token: 0x0600006C RID: 108 RVA: 0x00003430 File Offset: 0x00001630
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref AchievementOhNo.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<AchievementOhNo.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x0400004D RID: 77
			public bool is_achieved;

			// Token: 0x0400004E RID: 78
			[ReadOnly]
			[NoAlias]
			private ComponentDataFromEntity<CPatience> _ComponentDataFromEntity_CPatience_0;

			// Token: 0x0400004F RID: 79
			[ReadOnly]
			[NoAlias]
			private ComponentDataFromEntity<CIsOnFire> _ComponentDataFromEntity_CIsOnFire_1;

			// Token: 0x04000050 RID: 80
			private AchievementOhNo.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000051 RID: 81
			[NativeDisableUnsafePtrRestriction]
			private unsafe AchievementOhNo.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000052 RID: 82
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x02000028 RID: 40
			private struct LambdaParameterValueProviders
			{
				// Token: 0x0600006D RID: 109 RVA: 0x00003451 File Offset: 0x00001651
				public void ScheduleTimeInitialize(AchievementOhNo componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_places.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_group.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x0600006E RID: 110 RVA: 0x0000347C File Offset: 0x0000167C
				public AchievementOhNo.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new AchievementOhNo.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_places = this.forParameter_places.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_group = this.forParameter_group.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000053 RID: 83
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000054 RID: 84
				[ReadOnly]
				private LambdaParameterValueProvider_DynamicBuffer<CTablePlace> forParameter_places;

				// Token: 0x04000055 RID: 85
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<COccupiedByGroup> forParameter_group;

				// Token: 0x02000029 RID: 41
				public struct Runtimes
				{
					// Token: 0x04000056 RID: 86
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000057 RID: 87
					public LambdaParameterValueProvider_DynamicBuffer<CTablePlace>.Runtime runtime_places;

					// Token: 0x04000058 RID: 88
					public LambdaParameterValueProvider_IComponentData<COccupiedByGroup>.Runtime runtime_group;
				}
			}
		}
	}
}
