using System;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020003DC RID: 988
	public class MovePlayersIntoBounds : GenericSystemBase
	{
		// Token: 0x06000AF9 RID: 2809 RVA: 0x000307B0 File Offset: 0x0002E9B0
		protected override void Initialise()
		{
			base.Initialise();
			base.RequireSingletonForUpdate<MovePlayersIntoBounds.SPlayerLimits>();
			this.SpawnLocations = base.GetEntityQuery(new ComponentType[] { typeof(CPlayerSpawnLocation) });
			base.RequireForUpdate(this.SpawnLocations);
		}

		// Token: 0x06000AFA RID: 2810 RVA: 0x00030800 File Offset: 0x0002EA00
		protected override void OnUpdate()
		{
			MovePlayersIntoBounds.<>c__DisplayClass3_0 CS$<>8__locals1 = default(MovePlayersIntoBounds.<>c__DisplayClass3_0);
			CS$<>8__locals1.bounds = base.GetComponent<CBounds>(this._SingletonEntityQuery_SPlayerLimits_6.GetSingletonEntity()).Bounds;
			CS$<>8__locals1.locations = this.SpawnLocations.ToComponentDataArray<CPlayerSpawnLocation>(Allocator.TempJob);
			try
			{
				ForEachLambdaJobDescription entities = base.Entities;
				MovePlayersIntoBounds.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(MovePlayersIntoBounds.<>c__DisplayClass_OnUpdate_LambdaJob0);
				<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = MovePlayersIntoBounds.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
				this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<MovePlayersIntoBounds.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
				}
				finally
				{
					this.<>OnUpdate_LambdaJob0_profilerMarker.End();
				}
				<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
			}
			finally
			{
				((IDisposable)CS$<>8__locals1.locations).Dispose();
			}
		}

		// Token: 0x06000AFC RID: 2812 RVA: 0x0003090C File Offset: 0x0002EB0C
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = MovePlayersIntoBounds.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			MovePlayersIntoBounds.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(MovePlayersIntoBounds.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			this._SingletonEntityQuery_SPlayerLimits_6 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadOnly<MovePlayersIntoBounds.SPlayerLimits>() });
		}

		// Token: 0x06000AFD RID: 2813 RVA: 0x00030974 File Offset: 0x0002EB74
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

		// Token: 0x040009FC RID: 2556
		private EntityQuery SpawnLocations;

		// Token: 0x040009FD RID: 2557
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x040009FE RID: 2558
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x040009FF RID: 2559
		[ReadOnly]
		private EntityQuery _SingletonEntityQuery_SPlayerLimits_6;

		// Token: 0x020003DD RID: 989
		public struct SPlayerLimits : IComponentData
		{
		}

		// Token: 0x020003DF RID: 991
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000B00 RID: 2816 RVA: 0x000309FC File Offset: 0x0002EBFC
			internal void OriginalLambdaBody(Entity e, ref CPosition pos, in CPlayer player)
			{
				if (this.bounds.Contains(pos.Position))
				{
					return;
				}
				for (int i = 0; i < this.locations.Length; i++)
				{
					CPlayerSpawnLocation cplayerSpawnLocation = this.locations[i];
					if (cplayerSpawnLocation.Index == -1 || cplayerSpawnLocation.Index == player.Index || cplayerSpawnLocation.Index == this.locations.Length - 1)
					{
						pos = new CPosition(cplayerSpawnLocation.Location)
						{
							ForceSnap = true
						};
					}
				}
			}

			// Token: 0x06000B01 RID: 2817 RVA: 0x00030A88 File Offset: 0x0002EC88
			public void ReadFromDisplayClass(ref MovePlayersIntoBounds.<>c__DisplayClass3_0 displayClass)
			{
				this.bounds = displayClass.bounds;
				this.locations = displayClass.locations;
			}

			// Token: 0x06000B02 RID: 2818 RVA: 0x00030AA2 File Offset: 0x0002ECA2
			public void WriteToDisplayClass(ref MovePlayersIntoBounds.<>c__DisplayClass3_0 displayClass)
			{
				displayClass.bounds = this.bounds;
				displayClass.locations = this.locations;
			}

			// Token: 0x06000B03 RID: 2819 RVA: 0x00030ABC File Offset: 0x0002ECBC
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				MovePlayersIntoBounds.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000B04 RID: 2820 RVA: 0x00030B00 File Offset: 0x0002ED00
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref MovePlayersIntoBounds.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_pos.For(i), runtimes.runtime_player.For(i));
				}
			}

			// Token: 0x06000B05 RID: 2821 RVA: 0x00030B73 File Offset: 0x0002ED73
			public void ScheduleTimeInitialize(MovePlayersIntoBounds componentSystem, ref MovePlayersIntoBounds.<>c__DisplayClass3_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x06000B06 RID: 2822 RVA: 0x00030B8C File Offset: 0x0002ED8C
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref MovePlayersIntoBounds.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<MovePlayersIntoBounds.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000A02 RID: 2562
			public Bounds bounds;

			// Token: 0x04000A03 RID: 2563
			public NativeArray<CPlayerSpawnLocation> locations;

			// Token: 0x04000A04 RID: 2564
			private MovePlayersIntoBounds.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000A05 RID: 2565
			[NativeDisableUnsafePtrRestriction]
			private unsafe MovePlayersIntoBounds.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000A06 RID: 2566
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x020003E0 RID: 992
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000B07 RID: 2823 RVA: 0x00030BAD File Offset: 0x0002EDAD
				public void ScheduleTimeInitialize(MovePlayersIntoBounds componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_pos.ScheduleTimeInitialize(componentSystem, false);
					this.forParameter_player.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x06000B08 RID: 2824 RVA: 0x00030BD8 File Offset: 0x0002EDD8
				public MovePlayersIntoBounds.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new MovePlayersIntoBounds.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_pos = this.forParameter_pos.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_player = this.forParameter_player.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000A07 RID: 2567
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000A08 RID: 2568
				private LambdaParameterValueProvider_IComponentData<CPosition> forParameter_pos;

				// Token: 0x04000A09 RID: 2569
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CPlayer> forParameter_player;

				// Token: 0x020003E1 RID: 993
				public struct Runtimes
				{
					// Token: 0x04000A0A RID: 2570
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000A0B RID: 2571
					public LambdaParameterValueProvider_IComponentData<CPosition>.Runtime runtime_pos;

					// Token: 0x04000A0C RID: 2572
					public LambdaParameterValueProvider_IComponentData<CPlayer>.Runtime runtime_player;
				}
			}
		}
	}
}
