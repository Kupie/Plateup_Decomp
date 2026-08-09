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
	// Token: 0x02000006 RID: 6
	public class MovePlayersToStartTutorial : TutorialFirstFrameSystem
	{
		// Token: 0x06000011 RID: 17 RVA: 0x000028F4 File Offset: 0x00000AF4
		protected override void OnUpdate()
		{
			ForEachLambdaJobDescription entities = base.Entities;
			MovePlayersToStartTutorial.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(MovePlayersToStartTutorial.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = MovePlayersToStartTutorial.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<MovePlayersToStartTutorial.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
		}

		// Token: 0x06000013 RID: 19 RVA: 0x0000297C File Offset: 0x00000B7C
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = MovePlayersToStartTutorial.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			MovePlayersToStartTutorial.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(MovePlayersToStartTutorial.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000014 RID: 20 RVA: 0x000029B4 File Offset: 0x00000BB4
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

		// Token: 0x04000005 RID: 5
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000006 RID: 6
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x02000008 RID: 8
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000018 RID: 24 RVA: 0x00002A50 File Offset: 0x00000C50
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

			// Token: 0x06000019 RID: 25 RVA: 0x00002AE0 File Offset: 0x00000CE0
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				MovePlayersToStartTutorial.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x0600001A RID: 26 RVA: 0x00002B24 File Offset: 0x00000D24
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref MovePlayersToStartTutorial.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_pos.For(i), runtimes.runtime_player.For(i));
				}
			}

			// Token: 0x0600001B RID: 27 RVA: 0x00002B97 File Offset: 0x00000D97
			public void ScheduleTimeInitialize(MovePlayersToStartTutorial componentSystem)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
			}

			// Token: 0x0600001C RID: 28 RVA: 0x00002BA8 File Offset: 0x00000DA8
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref MovePlayersToStartTutorial.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<MovePlayersToStartTutorial.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000009 RID: 9
			private MovePlayersToStartTutorial.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x0400000A RID: 10
			[NativeDisableUnsafePtrRestriction]
			private unsafe MovePlayersToStartTutorial.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x0400000B RID: 11
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x02000009 RID: 9
			private struct LambdaParameterValueProviders
			{
				// Token: 0x0600001D RID: 29 RVA: 0x00002BC9 File Offset: 0x00000DC9
				public void ScheduleTimeInitialize(MovePlayersToStartTutorial componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_pos.ScheduleTimeInitialize(componentSystem, false);
					this.forParameter_player.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x0600001E RID: 30 RVA: 0x00002BF4 File Offset: 0x00000DF4
				public MovePlayersToStartTutorial.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new MovePlayersToStartTutorial.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_pos = this.forParameter_pos.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_player = this.forParameter_player.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x0400000C RID: 12
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x0400000D RID: 13
				private LambdaParameterValueProvider_IComponentData<CPosition> forParameter_pos;

				// Token: 0x0400000E RID: 14
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CPlayer> forParameter_player;

				// Token: 0x0200000A RID: 10
				public struct Runtimes
				{
					// Token: 0x0400000F RID: 15
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000010 RID: 16
					public LambdaParameterValueProvider_IComponentData<CPosition>.Runtime runtime_pos;

					// Token: 0x04000011 RID: 17
					public LambdaParameterValueProvider_IComponentData<CPlayer>.Runtime runtime_player;
				}
			}
		}
	}
}
