using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x020001BF RID: 447
	[UpdateInGroup(typeof(DetermineEffectsGroup))]
	public class DetermineTiles : GameEffectSystemBase
	{
		// Token: 0x060004A7 RID: 1191 RVA: 0x00013F50 File Offset: 0x00012150
		protected override void Initialise()
		{
			base.Initialise();
			this.EffectAppliers = base.GetEntityQuery(new ComponentType[]
			{
				typeof(CAppliesEffect),
				typeof(CEffectRangeTiles),
				typeof(CPosition)
			});
		}

		// Token: 0x060004A8 RID: 1192 RVA: 0x00013FB8 File Offset: 0x000121B8
		protected override void OnUpdate()
		{
			DetermineTiles.<>c__DisplayClass2_0 CS$<>8__locals1 = default(DetermineTiles.<>c__DisplayClass2_0);
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.effectors = this.EffectAppliers.ToEntityArray(Allocator.TempJob);
			ForEachLambdaJobDescription entities = base.Entities;
			DetermineTiles.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(DetermineTiles.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = DetermineTiles.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<DetermineTiles.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
			CS$<>8__locals1.effectors.Dispose();
		}

		// Token: 0x060004AA RID: 1194 RVA: 0x00014088 File Offset: 0x00012288
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = DetermineTiles.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			DetermineTiles.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(DetermineTiles.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x060004AB RID: 1195 RVA: 0x000140C0 File Offset: 0x000122C0
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadWrite<CAffectedBy>(),
				ComponentType.ReadOnly<CPosition>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x04000411 RID: 1041
		private EntityQuery EffectAppliers;

		// Token: 0x04000412 RID: 1042
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000413 RID: 1043
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x020001C1 RID: 449
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x060004AE RID: 1198 RVA: 0x00014148 File Offset: 0x00012348
			internal void OriginalLambdaBody(Entity e, ref DynamicBuffer<CAffectedBy> affected_by, in CPosition position)
			{
				for (int i = 0; i < this.effectors.Length; i++)
				{
					Entity entity = this.effectors[i];
					CEffectRangeTiles ceffectRangeTiles = this._ComponentDataFromEntity_CEffectRangeTiles_0[entity];
					if ((position - this._ComponentDataFromEntity_CPosition_1[entity].Position).Chebyshev() <= (float)ceffectRangeTiles.Tiles + 0.25f)
					{
						if (!ceffectRangeTiles.PassThroughWalls)
						{
							int room = this.<>4__this.TileManager.GetRoom(position);
							int room2 = this.<>4__this.TileManager.GetRoom(this._ComponentDataFromEntity_CPosition_1[entity]);
							if (room != room2)
							{
								goto IL_00AE;
							}
						}
						affected_by.Add(entity);
					}
					IL_00AE:;
				}
			}

			// Token: 0x060004AF RID: 1199 RVA: 0x00014218 File Offset: 0x00012418
			public void ReadFromDisplayClass(ref DetermineTiles.<>c__DisplayClass2_0 displayClass)
			{
				this.effectors = displayClass.effectors;
				this.<>4__this = displayClass.<>4__this;
			}

			// Token: 0x060004B0 RID: 1200 RVA: 0x00014232 File Offset: 0x00012432
			public void WriteToDisplayClass(ref DetermineTiles.<>c__DisplayClass2_0 displayClass)
			{
				displayClass.effectors = this.effectors;
				displayClass.<>4__this = this.<>4__this;
			}

			// Token: 0x060004B1 RID: 1201 RVA: 0x0001424C File Offset: 0x0001244C
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				DetermineTiles.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x060004B2 RID: 1202 RVA: 0x00014290 File Offset: 0x00012490
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref DetermineTiles.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					Entity entity = *runtimes.runtime_e.For(i);
					DynamicBuffer<CAffectedBy> dynamicBuffer = runtimes.runtime_affected_by.For(i);
					this.OriginalLambdaBody(entity, ref dynamicBuffer, runtimes.runtime_position.For(i));
				}
			}

			// Token: 0x060004B3 RID: 1203 RVA: 0x0001430B File Offset: 0x0001250B
			public void ScheduleTimeInitialize(DetermineTiles componentSystem, ref DetermineTiles.<>c__DisplayClass2_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
				this._ComponentDataFromEntity_CEffectRangeTiles_0 = componentSystem.GetComponentDataFromEntity<CEffectRangeTiles>(true);
				this._ComponentDataFromEntity_CPosition_1 = componentSystem.GetComponentDataFromEntity<CPosition>(true);
			}

			// Token: 0x060004B4 RID: 1204 RVA: 0x00014340 File Offset: 0x00012540
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref DetermineTiles.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<DetermineTiles.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000416 RID: 1046
			public NativeArray<Entity> effectors;

			// Token: 0x04000417 RID: 1047
			public DetermineTiles <>4__this;

			// Token: 0x04000418 RID: 1048
			[ReadOnly]
			[NoAlias]
			private ComponentDataFromEntity<CEffectRangeTiles> _ComponentDataFromEntity_CEffectRangeTiles_0;

			// Token: 0x04000419 RID: 1049
			[NoAlias]
			[ReadOnly]
			private ComponentDataFromEntity<CPosition> _ComponentDataFromEntity_CPosition_1;

			// Token: 0x0400041A RID: 1050
			private DetermineTiles.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x0400041B RID: 1051
			[NativeDisableUnsafePtrRestriction]
			private unsafe DetermineTiles.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x0400041C RID: 1052
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x020001C2 RID: 450
			private struct LambdaParameterValueProviders
			{
				// Token: 0x060004B5 RID: 1205 RVA: 0x00014361 File Offset: 0x00012561
				public void ScheduleTimeInitialize(DetermineTiles componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_affected_by.ScheduleTimeInitialize(componentSystem, false);
					this.forParameter_position.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x060004B6 RID: 1206 RVA: 0x0001438C File Offset: 0x0001258C
				public DetermineTiles.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new DetermineTiles.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_affected_by = this.forParameter_affected_by.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_position = this.forParameter_position.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x0400041D RID: 1053
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x0400041E RID: 1054
				private LambdaParameterValueProvider_DynamicBuffer<CAffectedBy> forParameter_affected_by;

				// Token: 0x0400041F RID: 1055
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CPosition> forParameter_position;

				// Token: 0x020001C3 RID: 451
				public struct Runtimes
				{
					// Token: 0x04000420 RID: 1056
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000421 RID: 1057
					public LambdaParameterValueProvider_DynamicBuffer<CAffectedBy>.Runtime runtime_affected_by;

					// Token: 0x04000422 RID: 1058
					public LambdaParameterValueProvider_IComponentData<CPosition>.Runtime runtime_position;
				}
			}
		}
	}
}
