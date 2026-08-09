using System;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020003E2 RID: 994
	public class MoveUnplacedPlayers : GenericSystemBase
	{
		// Token: 0x06000B09 RID: 2825 RVA: 0x00030C34 File Offset: 0x0002EE34
		protected override void Initialise()
		{
			base.Initialise();
			this.Locations = base.GetEntityQuery(new ComponentType[] { typeof(CPlayerSpawnLocation) });
			this.Players = base.GetEntityQuery(new ComponentType[] { typeof(CUnplacedPlayer) });
		}

		// Token: 0x06000B0A RID: 2826 RVA: 0x00030C98 File Offset: 0x0002EE98
		protected override void OnUpdate()
		{
			MoveUnplacedPlayers.<>c__DisplayClass3_0 CS$<>8__locals1 = default(MoveUnplacedPlayers.<>c__DisplayClass3_0);
			CS$<>8__locals1.locations = this.Locations.ToComponentDataArray<CPlayerSpawnLocation>(Allocator.Temp);
			ForEachLambdaJobDescription entities = base.Entities;
			MoveUnplacedPlayers.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(MoveUnplacedPlayers.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = MoveUnplacedPlayers.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<MoveUnplacedPlayers.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
			base.EntityManager.RemoveComponent<CUnplacedPlayer>(this.Players);
			CS$<>8__locals1.locations.Dispose();
		}

		// Token: 0x06000B0C RID: 2828 RVA: 0x00030D78 File Offset: 0x0002EF78
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = MoveUnplacedPlayers.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			MoveUnplacedPlayers.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(MoveUnplacedPlayers.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000B0D RID: 2829 RVA: 0x00030DB0 File Offset: 0x0002EFB0
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadOnly<CUnplacedPlayer>(),
				ComponentType.ReadWrite<CPosition>(),
				ComponentType.ReadOnly<CPlayer>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x04000A0D RID: 2573
		private EntityQuery Locations;

		// Token: 0x04000A0E RID: 2574
		private EntityQuery Players;

		// Token: 0x04000A0F RID: 2575
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000A10 RID: 2576
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x020003E4 RID: 996
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000B10 RID: 2832 RVA: 0x00030E48 File Offset: 0x0002F048
			internal void OriginalLambdaBody(Entity e, ref CPosition pos, in CPlayer player)
			{
				bool flag = false;
				Vector3 vector = Vector3.negativeInfinity;
				Vector3 vector2 = Vector3.zero;
				foreach (CPlayerSpawnLocation cplayerSpawnLocation in this.locations)
				{
					if (cplayerSpawnLocation.Index == player.Index)
					{
						vector = cplayerSpawnLocation.Location;
						flag = true;
					}
					if (cplayerSpawnLocation.Index == -1)
					{
						vector2 = cplayerSpawnLocation.Location;
					}
				}
				Vector3 vector3 = (flag ? vector : vector2);
				pos.Position = vector3;
				pos.ForceSnap = true;
			}

			// Token: 0x06000B11 RID: 2833 RVA: 0x00030EE8 File Offset: 0x0002F0E8
			public void ReadFromDisplayClass(ref MoveUnplacedPlayers.<>c__DisplayClass3_0 displayClass)
			{
				this.locations = displayClass.locations;
			}

			// Token: 0x06000B12 RID: 2834 RVA: 0x00030EF6 File Offset: 0x0002F0F6
			public void WriteToDisplayClass(ref MoveUnplacedPlayers.<>c__DisplayClass3_0 displayClass)
			{
				displayClass.locations = this.locations;
			}

			// Token: 0x06000B13 RID: 2835 RVA: 0x00030F04 File Offset: 0x0002F104
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				MoveUnplacedPlayers.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000B14 RID: 2836 RVA: 0x00030F48 File Offset: 0x0002F148
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref MoveUnplacedPlayers.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_pos.For(i), runtimes.runtime_player.For(i));
				}
			}

			// Token: 0x06000B15 RID: 2837 RVA: 0x00030FBB File Offset: 0x0002F1BB
			public void ScheduleTimeInitialize(MoveUnplacedPlayers componentSystem, ref MoveUnplacedPlayers.<>c__DisplayClass3_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x06000B16 RID: 2838 RVA: 0x00030FD4 File Offset: 0x0002F1D4
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref MoveUnplacedPlayers.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<MoveUnplacedPlayers.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000A12 RID: 2578
			public NativeArray<CPlayerSpawnLocation> locations;

			// Token: 0x04000A13 RID: 2579
			private MoveUnplacedPlayers.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000A14 RID: 2580
			[NativeDisableUnsafePtrRestriction]
			private unsafe MoveUnplacedPlayers.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000A15 RID: 2581
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x020003E5 RID: 997
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000B17 RID: 2839 RVA: 0x00030FF5 File Offset: 0x0002F1F5
				public void ScheduleTimeInitialize(MoveUnplacedPlayers componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_pos.ScheduleTimeInitialize(componentSystem, false);
					this.forParameter_player.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x06000B18 RID: 2840 RVA: 0x00031020 File Offset: 0x0002F220
				public MoveUnplacedPlayers.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new MoveUnplacedPlayers.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_pos = this.forParameter_pos.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_player = this.forParameter_player.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000A16 RID: 2582
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000A17 RID: 2583
				private LambdaParameterValueProvider_IComponentData<CPosition> forParameter_pos;

				// Token: 0x04000A18 RID: 2584
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CPlayer> forParameter_player;

				// Token: 0x020003E6 RID: 998
				public struct Runtimes
				{
					// Token: 0x04000A19 RID: 2585
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000A1A RID: 2586
					public LambdaParameterValueProvider_IComponentData<CPosition>.Runtime runtime_pos;

					// Token: 0x04000A1B RID: 2587
					public LambdaParameterValueProvider_IComponentData<CPlayer>.Runtime runtime_player;
				}
			}
		}
	}
}
