using System;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x020001F8 RID: 504
	public class FillAtInterval : GameSystemBase
	{
		// Token: 0x06000524 RID: 1316 RVA: 0x0001575F File Offset: 0x0001395F
		protected override void Initialise()
		{
			base.Initialise();
			base.RequireForUpdate(base.GetEntityQuery(new ComponentType[] { typeof(CFillAtInterval) }));
		}

		// Token: 0x06000525 RID: 1317 RVA: 0x00015790 File Offset: 0x00013990
		protected override void OnUpdate()
		{
			FillAtInterval.<>c__DisplayClass1_0 CS$<>8__locals1 = default(FillAtInterval.<>c__DisplayClass1_0);
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.delta = base.Time.DeltaTime;
			CS$<>8__locals1.is_night = base.Has<SIsNightTime>();
			ForEachLambdaJobDescription entities = base.Entities;
			FillAtInterval.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(FillAtInterval.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = FillAtInterval.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<FillAtInterval.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
		}

		// Token: 0x06000527 RID: 1319 RVA: 0x0001585C File Offset: 0x00013A5C
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = FillAtInterval.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			FillAtInterval.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(FillAtInterval.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000528 RID: 1320 RVA: 0x00015894 File Offset: 0x00013A94
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadWrite<CItemProvider>(),
				ComponentType.ReadWrite<CFillAtInterval>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x0400047B RID: 1147
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x0400047C RID: 1148
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x020001FA RID: 506
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x0600052B RID: 1323 RVA: 0x0001591C File Offset: 0x00013B1C
			internal void OriginalLambdaBody(Entity e, ref CItemProvider provider, ref CFillAtInterval fill)
			{
				if (fill.Amount <= 0)
				{
					return;
				}
				int num = provider.Maximum;
				CItemHolder citemHolder;
				if (provider.AutoPlaceOnHolder && this.<>4__this.Require<CItemHolder>(e, out citemHolder) && citemHolder.HeldItem != default(Entity))
				{
					num--;
				}
				if (this.is_night || provider.Available >= num)
				{
					fill.CurrentDurationSeconds = 0f;
					return;
				}
				fill.CurrentDurationSeconds += this.delta;
				if (fill.CurrentDurationSeconds < fill.IntervalSeconds)
				{
					return;
				}
				fill.CurrentDurationSeconds = 0f;
				provider.Available = Math.Min(fill.Amount + provider.Available, num);
			}

			// Token: 0x0600052C RID: 1324 RVA: 0x000159CF File Offset: 0x00013BCF
			public void ReadFromDisplayClass(ref FillAtInterval.<>c__DisplayClass1_0 displayClass)
			{
				this.<>4__this = displayClass.<>4__this;
				this.is_night = displayClass.is_night;
				this.delta = displayClass.delta;
			}

			// Token: 0x0600052D RID: 1325 RVA: 0x000159F5 File Offset: 0x00013BF5
			public void WriteToDisplayClass(ref FillAtInterval.<>c__DisplayClass1_0 displayClass)
			{
				displayClass.<>4__this = this.<>4__this;
				displayClass.is_night = this.is_night;
				displayClass.delta = this.delta;
			}

			// Token: 0x0600052E RID: 1326 RVA: 0x00015A1C File Offset: 0x00013C1C
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				FillAtInterval.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x0600052F RID: 1327 RVA: 0x00015A60 File Offset: 0x00013C60
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref FillAtInterval.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_provider.For(i), runtimes.runtime_fill.For(i));
				}
			}

			// Token: 0x06000530 RID: 1328 RVA: 0x00015AD3 File Offset: 0x00013CD3
			public void ScheduleTimeInitialize(FillAtInterval componentSystem, ref FillAtInterval.<>c__DisplayClass1_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x06000531 RID: 1329 RVA: 0x00015AEC File Offset: 0x00013CEC
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref FillAtInterval.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<FillAtInterval.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000480 RID: 1152
			public FillAtInterval <>4__this;

			// Token: 0x04000481 RID: 1153
			public bool is_night;

			// Token: 0x04000482 RID: 1154
			public float delta;

			// Token: 0x04000483 RID: 1155
			private FillAtInterval.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000484 RID: 1156
			[NativeDisableUnsafePtrRestriction]
			private unsafe FillAtInterval.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000485 RID: 1157
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x020001FB RID: 507
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000532 RID: 1330 RVA: 0x00015B0D File Offset: 0x00013D0D
				public void ScheduleTimeInitialize(FillAtInterval componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_provider.ScheduleTimeInitialize(componentSystem, false);
					this.forParameter_fill.ScheduleTimeInitialize(componentSystem, false);
				}

				// Token: 0x06000533 RID: 1331 RVA: 0x00015B38 File Offset: 0x00013D38
				public FillAtInterval.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new FillAtInterval.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_provider = this.forParameter_provider.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_fill = this.forParameter_fill.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000486 RID: 1158
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000487 RID: 1159
				private LambdaParameterValueProvider_IComponentData<CItemProvider> forParameter_provider;

				// Token: 0x04000488 RID: 1160
				private LambdaParameterValueProvider_IComponentData<CFillAtInterval> forParameter_fill;

				// Token: 0x020001FC RID: 508
				public struct Runtimes
				{
					// Token: 0x04000489 RID: 1161
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x0400048A RID: 1162
					public LambdaParameterValueProvider_IComponentData<CItemProvider>.Runtime runtime_provider;

					// Token: 0x0400048B RID: 1163
					public LambdaParameterValueProvider_IComponentData<CFillAtInterval>.Runtime runtime_fill;
				}
			}
		}
	}
}
