using System;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x020004BE RID: 1214
	public class TrackLowestPatience : GameSystemBase
	{
		// Token: 0x06000DAB RID: 3499 RVA: 0x0003AC4C File Offset: 0x00038E4C
		protected override void Initialise()
		{
			base.Initialise();
			this.CustomersWithoutLowest = base.GetEntityQuery(new ComponentType[]
			{
				typeof(CPatience),
				typeof(TrackLowestPatience.CLowestPatienceLevel)
			});
		}

		// Token: 0x06000DAC RID: 3500 RVA: 0x0003ACA0 File Offset: 0x00038EA0
		protected override void OnUpdate()
		{
			base.EntityManager.AddComponent<TrackLowestPatience.CLowestPatienceLevel>(this.CustomersWithoutLowest);
			ForEachLambdaJobDescription entities = base.Entities;
			TrackLowestPatience.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(TrackLowestPatience.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = TrackLowestPatience.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<TrackLowestPatience.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
		}

		// Token: 0x06000DAE RID: 3502 RVA: 0x0003AD40 File Offset: 0x00038F40
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = TrackLowestPatience.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			TrackLowestPatience.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(TrackLowestPatience.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000DAF RID: 3503 RVA: 0x0003AD78 File Offset: 0x00038F78
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadWrite<TrackLowestPatience.CLowestPatienceLevel>(),
				ComponentType.ReadOnly<CPatience>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x04000D0B RID: 3339
		private EntityQuery CustomersWithoutLowest;

		// Token: 0x04000D0C RID: 3340
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000D0D RID: 3341
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x020004BF RID: 1215
		public struct CLowestPatienceLevel : IComponentData
		{
			// Token: 0x06000DB0 RID: 3504 RVA: 0x0003ADEC File Offset: 0x00038FEC
			public static implicit operator TrackLowestPatience.CLowestPatienceLevel(float f)
			{
				return new TrackLowestPatience.CLowestPatienceLevel
				{
					LargestLoss = 1f - f
				};
			}

			// Token: 0x06000DB1 RID: 3505 RVA: 0x0003AE10 File Offset: 0x00039010
			public static implicit operator float(TrackLowestPatience.CLowestPatienceLevel f)
			{
				return f.LowestLevel;
			}

			// Token: 0x17000038 RID: 56
			// (get) Token: 0x06000DB2 RID: 3506 RVA: 0x0003AE19 File Offset: 0x00039019
			public float LowestLevel
			{
				get
				{
					return 1f - this.LargestLoss;
				}
			}

			// Token: 0x06000DB3 RID: 3507 RVA: 0x0003AE28 File Offset: 0x00039028
			public void UpdateUsing(CPatience patience)
			{
				float num = 1f - patience.RemainingTime / patience.StartTime;
				if (num > this.LargestLoss)
				{
					this.LargestLoss = num;
				}
			}

			// Token: 0x04000D0E RID: 3342
			private float LargestLoss;
		}

		// Token: 0x020004C1 RID: 1217
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000DB7 RID: 3511 RVA: 0x0003AE65 File Offset: 0x00039065
			internal void OriginalLambdaBody(Entity e, ref TrackLowestPatience.CLowestPatienceLevel lowest, in CPatience patience)
			{
				lowest.UpdateUsing(patience);
			}

			// Token: 0x06000DB8 RID: 3512 RVA: 0x0003AE74 File Offset: 0x00039074
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				TrackLowestPatience.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000DB9 RID: 3513 RVA: 0x0003AEB8 File Offset: 0x000390B8
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref TrackLowestPatience.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_lowest.For(i), runtimes.runtime_patience.For(i));
				}
			}

			// Token: 0x06000DBA RID: 3514 RVA: 0x0003AF2B File Offset: 0x0003912B
			public void ScheduleTimeInitialize(TrackLowestPatience componentSystem)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
			}

			// Token: 0x06000DBB RID: 3515 RVA: 0x0003AF3C File Offset: 0x0003913C
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref TrackLowestPatience.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<TrackLowestPatience.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000D11 RID: 3345
			private TrackLowestPatience.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000D12 RID: 3346
			[NativeDisableUnsafePtrRestriction]
			private unsafe TrackLowestPatience.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000D13 RID: 3347
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x020004C2 RID: 1218
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000DBC RID: 3516 RVA: 0x0003AF5D File Offset: 0x0003915D
				public void ScheduleTimeInitialize(TrackLowestPatience componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_lowest.ScheduleTimeInitialize(componentSystem, false);
					this.forParameter_patience.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x06000DBD RID: 3517 RVA: 0x0003AF88 File Offset: 0x00039188
				public TrackLowestPatience.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new TrackLowestPatience.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_lowest = this.forParameter_lowest.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_patience = this.forParameter_patience.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000D14 RID: 3348
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000D15 RID: 3349
				private LambdaParameterValueProvider_IComponentData<TrackLowestPatience.CLowestPatienceLevel> forParameter_lowest;

				// Token: 0x04000D16 RID: 3350
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CPatience> forParameter_patience;

				// Token: 0x020004C3 RID: 1219
				public struct Runtimes
				{
					// Token: 0x04000D17 RID: 3351
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000D18 RID: 3352
					public LambdaParameterValueProvider_IComponentData<TrackLowestPatience.CLowestPatienceLevel>.Runtime runtime_lowest;

					// Token: 0x04000D19 RID: 3353
					public LambdaParameterValueProvider_IComponentData<CPatience>.Runtime runtime_patience;
				}
			}
		}
	}
}
