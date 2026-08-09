using System;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x02000219 RID: 537
	public class SnapMessToTile : GameSystemBase
	{
		// Token: 0x060005A9 RID: 1449 RVA: 0x00017CC4 File Offset: 0x00015EC4
		protected override void OnUpdate()
		{
			ForEachLambdaJobDescription entities = base.Entities;
			SnapMessToTile.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(SnapMessToTile.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = SnapMessToTile.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<SnapMessToTile.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
		}

		// Token: 0x060005AB RID: 1451 RVA: 0x00017D44 File Offset: 0x00015F44
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = SnapMessToTile.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			SnapMessToTile.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(SnapMessToTile.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x060005AC RID: 1452 RVA: 0x00017D7C File Offset: 0x00015F7C
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadWrite<CPosition>(),
				ComponentType.ReadOnly<CSnapToTile>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x040004E5 RID: 1253
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x040004E6 RID: 1254
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x0200021B RID: 539
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x060005B0 RID: 1456 RVA: 0x00017DFB File Offset: 0x00015FFB
			internal void OriginalLambdaBody(Entity e, ref CPosition pos, in CSnapToTile snap)
			{
				pos.Position = pos.Position.Rounded();
			}

			// Token: 0x060005B1 RID: 1457 RVA: 0x00017E10 File Offset: 0x00016010
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				SnapMessToTile.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x060005B2 RID: 1458 RVA: 0x00017E54 File Offset: 0x00016054
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref SnapMessToTile.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					Entity entity = *runtimes.runtime_e.For(i);
					ref CPosition ptr = ref runtimes.runtime_pos.For(i);
					CSnapToTile csnapToTile = runtimes.runtime_snap.For(i);
					this.OriginalLambdaBody(entity, ref ptr, in csnapToTile);
				}
			}

			// Token: 0x060005B3 RID: 1459 RVA: 0x00017ECF File Offset: 0x000160CF
			public void ScheduleTimeInitialize(SnapMessToTile componentSystem)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
			}

			// Token: 0x060005B4 RID: 1460 RVA: 0x00017EE0 File Offset: 0x000160E0
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref SnapMessToTile.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<SnapMessToTile.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x040004E9 RID: 1257
			private SnapMessToTile.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x040004EA RID: 1258
			[NativeDisableUnsafePtrRestriction]
			private unsafe SnapMessToTile.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x040004EB RID: 1259
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x0200021C RID: 540
			private struct LambdaParameterValueProviders
			{
				// Token: 0x060005B5 RID: 1461 RVA: 0x00017F01 File Offset: 0x00016101
				public void ScheduleTimeInitialize(SnapMessToTile componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_pos.ScheduleTimeInitialize(componentSystem, false);
					this.forParameter_snap.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x060005B6 RID: 1462 RVA: 0x00017F2C File Offset: 0x0001612C
				public SnapMessToTile.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new SnapMessToTile.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_pos = this.forParameter_pos.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_snap = this.forParameter_snap.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x040004EC RID: 1260
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x040004ED RID: 1261
				private LambdaParameterValueProvider_IComponentData<CPosition> forParameter_pos;

				// Token: 0x040004EE RID: 1262
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData_Tag<CSnapToTile> forParameter_snap;

				// Token: 0x0200021D RID: 541
				public struct Runtimes
				{
					// Token: 0x040004EF RID: 1263
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x040004F0 RID: 1264
					public LambdaParameterValueProvider_IComponentData<CPosition>.Runtime runtime_pos;

					// Token: 0x040004F1 RID: 1265
					public LambdaParameterValueProvider_IComponentData_Tag<CSnapToTile>.Runtime runtime_snap;
				}
			}
		}
	}
}
