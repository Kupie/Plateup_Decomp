using System;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Mathematics;
using Unity.Profiling;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x0200001E RID: 30
	public class MovePlayersToStartFranchiseBuilder : FranchiseBuilderFirstFrameSystem
	{
		// Token: 0x06000062 RID: 98 RVA: 0x00004174 File Offset: 0x00002374
		protected override void OnUpdate()
		{
			ForEachLambdaJobDescription entities = base.Entities;
			MovePlayersToStartFranchiseBuilder.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(MovePlayersToStartFranchiseBuilder.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = MovePlayersToStartFranchiseBuilder.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<MovePlayersToStartFranchiseBuilder.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
		}

		// Token: 0x06000064 RID: 100 RVA: 0x000041F4 File Offset: 0x000023F4
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = MovePlayersToStartFranchiseBuilder.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			MovePlayersToStartFranchiseBuilder.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(MovePlayersToStartFranchiseBuilder.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000065 RID: 101 RVA: 0x0000422C File Offset: 0x0000242C
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadWrite<CPosition>(),
				ComponentType.ReadOnly<CPlayer>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x04000049 RID: 73
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x0400004A RID: 74
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x02000020 RID: 32
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000069 RID: 105 RVA: 0x000042C0 File Offset: 0x000024C0
			internal void OriginalLambdaBody(Entity e, ref CPosition pos, in CPlayer player)
			{
				float num = math.pow(-1f, (float)player.Index);
				int num2 = 1 + player.Index / 2;
				pos = new CPosition
				{
					Position = new Vector3((float)num2 * num, 0f, 0f),
					ForceSnap = true,
					Rotation = quaternion.LookRotation(new float3(0f, 0f, 1f), new float3(0f, 1f, 0f))
				};
			}

			// Token: 0x0600006A RID: 106 RVA: 0x00004350 File Offset: 0x00002550
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				MovePlayersToStartFranchiseBuilder.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x0600006B RID: 107 RVA: 0x00004394 File Offset: 0x00002594
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref MovePlayersToStartFranchiseBuilder.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_pos.For(i), runtimes.runtime_player.For(i));
				}
			}

			// Token: 0x0600006C RID: 108 RVA: 0x00004407 File Offset: 0x00002607
			public void ScheduleTimeInitialize(MovePlayersToStartFranchiseBuilder componentSystem)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
			}

			// Token: 0x0600006D RID: 109 RVA: 0x00004418 File Offset: 0x00002618
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref MovePlayersToStartFranchiseBuilder.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<MovePlayersToStartFranchiseBuilder.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x0400004D RID: 77
			private MovePlayersToStartFranchiseBuilder.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x0400004E RID: 78
			[NativeDisableUnsafePtrRestriction]
			private unsafe MovePlayersToStartFranchiseBuilder.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x0400004F RID: 79
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x02000021 RID: 33
			private struct LambdaParameterValueProviders
			{
				// Token: 0x0600006E RID: 110 RVA: 0x00004439 File Offset: 0x00002639
				public void ScheduleTimeInitialize(MovePlayersToStartFranchiseBuilder componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_pos.ScheduleTimeInitialize(componentSystem, false);
					this.forParameter_player.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x0600006F RID: 111 RVA: 0x00004464 File Offset: 0x00002664
				public MovePlayersToStartFranchiseBuilder.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new MovePlayersToStartFranchiseBuilder.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_pos = this.forParameter_pos.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_player = this.forParameter_player.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000050 RID: 80
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000051 RID: 81
				private LambdaParameterValueProvider_IComponentData<CPosition> forParameter_pos;

				// Token: 0x04000052 RID: 82
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CPlayer> forParameter_player;

				// Token: 0x02000022 RID: 34
				public struct Runtimes
				{
					// Token: 0x04000053 RID: 83
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000054 RID: 84
					public LambdaParameterValueProvider_IComponentData<CPosition>.Runtime runtime_pos;

					// Token: 0x04000055 RID: 85
					public LambdaParameterValueProvider_IComponentData<CPlayer>.Runtime runtime_player;
				}
			}
		}
	}
}
