using System;
using System.Runtime.InteropServices;
using KitchenData;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020004A4 RID: 1188
	public class FindHostStandQueuePoints : TableUpdateSystem
	{
		// Token: 0x06000D52 RID: 3410 RVA: 0x000396A8 File Offset: 0x000378A8
		protected override void Initialise()
		{
			base.Initialise();
			this.StandsWithoutLocation = base.GetEntityQuery(new EntityQueryDesc[] { new QueryHelper().All(new ComponentType[]
			{
				typeof(CApplianceHostStand),
				typeof(CPathable)
			}).None(new ComponentType[] { typeof(CHostStandQueueLocation) }) });
		}

		// Token: 0x06000D53 RID: 3411 RVA: 0x00039734 File Offset: 0x00037934
		protected override void OnUpdate()
		{
			base.EntityManager.AddComponent<CHostStandQueueLocation>(this.StandsWithoutLocation);
			ForEachLambdaJobDescription entities = base.Entities;
			FindHostStandQueuePoints.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(FindHostStandQueuePoints.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = FindHostStandQueuePoints.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<FindHostStandQueuePoints.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
		}

		// Token: 0x06000D54 RID: 3412 RVA: 0x000397CC File Offset: 0x000379CC
		protected bool ValidateLocation(Vector3 pos, int stand_room, Vector3 candidate)
		{
			return !(base.TileManager.GetOccupant(candidate, OccupancyLayer.Default) != default(Entity)) && (base.TileManager.GetRoom(candidate) == stand_room || base.TileManager.CanReach(pos, candidate, false));
		}

		// Token: 0x06000D57 RID: 3415 RVA: 0x00039930 File Offset: 0x00037B30
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = FindHostStandQueuePoints.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			FindHostStandQueuePoints.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(FindHostStandQueuePoints.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000D58 RID: 3416 RVA: 0x00039968 File Offset: 0x00037B68
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadOnly<CApplianceHostStand>(),
				ComponentType.ReadWrite<CHostStandQueueLocation>(),
				ComponentType.ReadOnly<CPosition>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x04000CBC RID: 3260
		private EntityQuery StandsWithoutLocation;

		// Token: 0x04000CBD RID: 3261
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000CBE RID: 3262
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x020004A5 RID: 1189
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000D59 RID: 3417 RVA: 0x000399EB File Offset: 0x00037BEB
			public void OriginalLambdaBody(Entity e, ref CHostStandQueueLocation loc, [In] ref CPosition pos)
			{
				this.hostInstance.<OnUpdate>b__2_0(e, ref loc, in pos);
			}

			// Token: 0x06000D5A RID: 3418 RVA: 0x00039A04 File Offset: 0x00037C04
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				FindHostStandQueuePoints.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000D5B RID: 3419 RVA: 0x00039A48 File Offset: 0x00037C48
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref FindHostStandQueuePoints.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_loc.For(i), runtimes.runtime_pos.For(i));
				}
			}

			// Token: 0x06000D5C RID: 3420 RVA: 0x00039ABB File Offset: 0x00037CBB
			public void ScheduleTimeInitialize(FindHostStandQueuePoints componentSystem)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.hostInstance = componentSystem;
			}

			// Token: 0x06000D5D RID: 3421 RVA: 0x00039AD4 File Offset: 0x00037CD4
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref FindHostStandQueuePoints.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<FindHostStandQueuePoints.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000CBF RID: 3263
			public FindHostStandQueuePoints hostInstance;

			// Token: 0x04000CC0 RID: 3264
			private FindHostStandQueuePoints.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000CC1 RID: 3265
			[NativeDisableUnsafePtrRestriction]
			private unsafe FindHostStandQueuePoints.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000CC2 RID: 3266
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x020004A6 RID: 1190
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000D5E RID: 3422 RVA: 0x00039AF5 File Offset: 0x00037CF5
				public void ScheduleTimeInitialize(FindHostStandQueuePoints componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_loc.ScheduleTimeInitialize(componentSystem, false);
					this.forParameter_pos.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x06000D5F RID: 3423 RVA: 0x00039B20 File Offset: 0x00037D20
				public FindHostStandQueuePoints.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new FindHostStandQueuePoints.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_loc = this.forParameter_loc.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_pos = this.forParameter_pos.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000CC3 RID: 3267
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000CC4 RID: 3268
				private LambdaParameterValueProvider_IComponentData<CHostStandQueueLocation> forParameter_loc;

				// Token: 0x04000CC5 RID: 3269
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CPosition> forParameter_pos;

				// Token: 0x020004A7 RID: 1191
				public struct Runtimes
				{
					// Token: 0x04000CC6 RID: 3270
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000CC7 RID: 3271
					public LambdaParameterValueProvider_IComponentData<CHostStandQueueLocation>.Runtime runtime_loc;

					// Token: 0x04000CC8 RID: 3272
					public LambdaParameterValueProvider_IComponentData<CPosition>.Runtime runtime_pos;
				}
			}
		}
	}
}
