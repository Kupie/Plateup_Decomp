using System;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000211 RID: 529
	public class CreateNewSpills : GameSystemBase
	{
		// Token: 0x0600058E RID: 1422 RVA: 0x00017482 File Offset: 0x00015682
		protected override void Initialise()
		{
			base.Initialise();
			base.RequireForUpdate(base.GetEntityQuery(new ComponentType[] { typeof(CCausesSpills) }));
		}

		// Token: 0x0600058F RID: 1423 RVA: 0x000174B4 File Offset: 0x000156B4
		protected override void OnUpdate()
		{
			CreateNewSpills.<>c__DisplayClass1_0 CS$<>8__locals1 = default(CreateNewSpills.<>c__DisplayClass1_0);
			CS$<>8__locals1.ecb = base.GetCommandBuffer(ECB.End);
			CS$<>8__locals1.dt = base.Time.DeltaTime;
			ForEachLambdaJobDescription entities = base.Entities;
			CreateNewSpills.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(CreateNewSpills.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = CreateNewSpills.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<CreateNewSpills.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
			ForEachLambdaJobDescription entities2 = base.Entities;
			CreateNewSpills.<>c__DisplayClass_OnUpdate_LambdaJob1 <>c__DisplayClass_OnUpdate_LambdaJob2 = default(CreateNewSpills.<>c__DisplayClass_OnUpdate_LambdaJob1);
			<>c__DisplayClass_OnUpdate_LambdaJob2.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery2 = this.<>OnUpdate_LambdaJob1_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst2 = CreateNewSpills.<>c__DisplayClass_OnUpdate_LambdaJob1.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob1_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<CreateNewSpills.<>c__DisplayClass_OnUpdate_LambdaJob1>(ref <>c__DisplayClass_OnUpdate_LambdaJob2, entityQuery2, s_RunWithoutJobSystemDelegateFieldNoBurst2);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob1_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob2.WriteToDisplayClass(ref CS$<>8__locals1);
		}

		// Token: 0x06000591 RID: 1425 RVA: 0x00017604 File Offset: 0x00015804
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = CreateNewSpills.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			CreateNewSpills.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(CreateNewSpills.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			this.<>OnUpdate_LambdaJob1_entityQuery = CreateNewSpills.<>GetEntityQuery_ForOnUpdate_LambdaJob1_From(this);
			CreateNewSpills.<>c__DisplayClass_OnUpdate_LambdaJob1.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(CreateNewSpills.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob1_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob1");
		}

		// Token: 0x06000592 RID: 1426 RVA: 0x00017674 File Offset: 0x00015874
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadOnly<CCausesSpills>(),
				ComponentType.ReadOnly<CPosition>(),
				ComponentType.ReadOnly<CApplyingProcess>()
			};
			entityQueryDesc.None = new ComponentType[]
			{
				ComponentType.ReadWrite<CMessRequest>(),
				ComponentType.ReadWrite<CPreventUse>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x06000593 RID: 1427 RVA: 0x0001772C File Offset: 0x0001592C
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob1_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadOnly<CCausesSpills>(),
				ComponentType.ReadOnly<CPosition>(),
				ComponentType.ReadOnly<CTakesDuration>()
			};
			entityQueryDesc.None = new ComponentType[]
			{
				ComponentType.ReadWrite<CMessRequest>(),
				ComponentType.ReadWrite<CPreventUse>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x040004C5 RID: 1221
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x040004C6 RID: 1222
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x040004C7 RID: 1223
		private EntityQuery <>OnUpdate_LambdaJob1_entityQuery;

		// Token: 0x040004C8 RID: 1224
		private ProfilerMarker <>OnUpdate_LambdaJob1_profilerMarker;

		// Token: 0x02000213 RID: 531
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000597 RID: 1431 RVA: 0x0001780C File Offset: 0x00015A0C
			internal void OriginalLambdaBody(Entity e, in CCausesSpills spills, in CPosition pos, in CApplyingProcess applying_process)
			{
				if (applying_process.Process == 0)
				{
					return;
				}
				if (global::UnityEngine.Random.value < spills.Rate * this.dt)
				{
					Entity entity = this.ecb.CreateEntity();
					this.ecb.AddComponent<CMessRequest>(entity, new CMessRequest
					{
						ID = spills.ID,
						OverwriteOtherMesses = spills.OverwriteOtherMesses
					});
					this.ecb.AddComponent<CPosition>(entity, pos);
				}
			}

			// Token: 0x06000598 RID: 1432 RVA: 0x00017884 File Offset: 0x00015A84
			public void ReadFromDisplayClass(ref CreateNewSpills.<>c__DisplayClass1_0 displayClass)
			{
				this.dt = displayClass.dt;
				this.ecb = displayClass.ecb;
			}

			// Token: 0x06000599 RID: 1433 RVA: 0x0001789E File Offset: 0x00015A9E
			public void WriteToDisplayClass(ref CreateNewSpills.<>c__DisplayClass1_0 displayClass)
			{
				displayClass.dt = this.dt;
				displayClass.ecb = this.ecb;
			}

			// Token: 0x0600059A RID: 1434 RVA: 0x000178B8 File Offset: 0x00015AB8
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				CreateNewSpills.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x0600059B RID: 1435 RVA: 0x000178FC File Offset: 0x00015AFC
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref CreateNewSpills.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_spills.For(i), runtimes.runtime_pos.For(i), runtimes.runtime_applying_process.For(i));
				}
			}

			// Token: 0x0600059C RID: 1436 RVA: 0x0001797E File Offset: 0x00015B7E
			public void ScheduleTimeInitialize(CreateNewSpills componentSystem, ref CreateNewSpills.<>c__DisplayClass1_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x0600059D RID: 1437 RVA: 0x00017998 File Offset: 0x00015B98
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref CreateNewSpills.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<CreateNewSpills.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x040004CB RID: 1227
			public float dt;

			// Token: 0x040004CC RID: 1228
			public EntityCommandBuffer ecb;

			// Token: 0x040004CD RID: 1229
			private CreateNewSpills.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x040004CE RID: 1230
			[NativeDisableUnsafePtrRestriction]
			private unsafe CreateNewSpills.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x040004CF RID: 1231
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x02000214 RID: 532
			private struct LambdaParameterValueProviders
			{
				// Token: 0x0600059E RID: 1438 RVA: 0x000179B9 File Offset: 0x00015BB9
				public void ScheduleTimeInitialize(CreateNewSpills componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_spills.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_pos.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_applying_process.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x0600059F RID: 1439 RVA: 0x000179F0 File Offset: 0x00015BF0
				public CreateNewSpills.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new CreateNewSpills.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_spills = this.forParameter_spills.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_pos = this.forParameter_pos.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_applying_process = this.forParameter_applying_process.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x040004D0 RID: 1232
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x040004D1 RID: 1233
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CCausesSpills> forParameter_spills;

				// Token: 0x040004D2 RID: 1234
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CPosition> forParameter_pos;

				// Token: 0x040004D3 RID: 1235
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CApplyingProcess> forParameter_applying_process;

				// Token: 0x02000215 RID: 533
				public struct Runtimes
				{
					// Token: 0x040004D4 RID: 1236
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x040004D5 RID: 1237
					public LambdaParameterValueProvider_IComponentData<CCausesSpills>.Runtime runtime_spills;

					// Token: 0x040004D6 RID: 1238
					public LambdaParameterValueProvider_IComponentData<CPosition>.Runtime runtime_pos;

					// Token: 0x040004D7 RID: 1239
					public LambdaParameterValueProvider_IComponentData<CApplyingProcess>.Runtime runtime_applying_process;
				}
			}
		}

		// Token: 0x02000216 RID: 534
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob1 : IJobChunk
		{
			// Token: 0x060005A0 RID: 1440 RVA: 0x00017A60 File Offset: 0x00015C60
			internal void OriginalLambdaBody(Entity e, in CCausesSpills spills, in CPosition pos, in CTakesDuration duration)
			{
				if (!duration.Active || duration.CurrentChange <= 0f)
				{
					return;
				}
				if (global::UnityEngine.Random.value < spills.Rate * this.dt)
				{
					Entity entity = this.ecb.CreateEntity();
					this.ecb.AddComponent<CMessRequest>(entity, new CMessRequest
					{
						ID = spills.ID,
						OverwriteOtherMesses = spills.OverwriteOtherMesses
					});
					this.ecb.AddComponent<CPosition>(entity, pos);
				}
			}

			// Token: 0x060005A1 RID: 1441 RVA: 0x00017AE6 File Offset: 0x00015CE6
			public void ReadFromDisplayClass(ref CreateNewSpills.<>c__DisplayClass1_0 displayClass)
			{
				this.dt = displayClass.dt;
				this.ecb = displayClass.ecb;
			}

			// Token: 0x060005A2 RID: 1442 RVA: 0x00017B00 File Offset: 0x00015D00
			public void WriteToDisplayClass(ref CreateNewSpills.<>c__DisplayClass1_0 displayClass)
			{
				displayClass.dt = this.dt;
				displayClass.ecb = this.ecb;
			}

			// Token: 0x060005A3 RID: 1443 RVA: 0x00017B1C File Offset: 0x00015D1C
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				CreateNewSpills.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x060005A4 RID: 1444 RVA: 0x00017B60 File Offset: 0x00015D60
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref CreateNewSpills.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_spills.For(i), runtimes.runtime_pos.For(i), runtimes.runtime_duration.For(i));
				}
			}

			// Token: 0x060005A5 RID: 1445 RVA: 0x00017BE2 File Offset: 0x00015DE2
			public void ScheduleTimeInitialize(CreateNewSpills componentSystem, ref CreateNewSpills.<>c__DisplayClass1_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x060005A6 RID: 1446 RVA: 0x00017BFC File Offset: 0x00015DFC
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref CreateNewSpills.<>c__DisplayClass_OnUpdate_LambdaJob1 ptr = ref UnsafeUtility.AsRef<CreateNewSpills.<>c__DisplayClass_OnUpdate_LambdaJob1>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x040004D8 RID: 1240
			public float dt;

			// Token: 0x040004D9 RID: 1241
			public EntityCommandBuffer ecb;

			// Token: 0x040004DA RID: 1242
			private CreateNewSpills.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x040004DB RID: 1243
			[NativeDisableUnsafePtrRestriction]
			private unsafe CreateNewSpills.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x040004DC RID: 1244
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x02000217 RID: 535
			private struct LambdaParameterValueProviders
			{
				// Token: 0x060005A7 RID: 1447 RVA: 0x00017C1D File Offset: 0x00015E1D
				public void ScheduleTimeInitialize(CreateNewSpills componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_spills.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_pos.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_duration.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x060005A8 RID: 1448 RVA: 0x00017C54 File Offset: 0x00015E54
				public CreateNewSpills.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new CreateNewSpills.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_spills = this.forParameter_spills.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_pos = this.forParameter_pos.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_duration = this.forParameter_duration.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x040004DD RID: 1245
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x040004DE RID: 1246
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CCausesSpills> forParameter_spills;

				// Token: 0x040004DF RID: 1247
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CPosition> forParameter_pos;

				// Token: 0x040004E0 RID: 1248
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CTakesDuration> forParameter_duration;

				// Token: 0x02000218 RID: 536
				public struct Runtimes
				{
					// Token: 0x040004E1 RID: 1249
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x040004E2 RID: 1250
					public LambdaParameterValueProvider_IComponentData<CCausesSpills>.Runtime runtime_spills;

					// Token: 0x040004E3 RID: 1251
					public LambdaParameterValueProvider_IComponentData<CPosition>.Runtime runtime_pos;

					// Token: 0x040004E4 RID: 1252
					public LambdaParameterValueProvider_IComponentData<CTakesDuration>.Runtime runtime_duration;
				}
			}
		}
	}
}
