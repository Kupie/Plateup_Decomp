using System;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000126 RID: 294
	[UpdateInGroup(typeof(PostTransitionGroup))]
	public class MovePlayersToStartRestaurant : RestaurantInitialisationSystem
	{
		// Token: 0x060003E6 RID: 998 RVA: 0x0001224C File Offset: 0x0001044C
		protected override void OnUpdate()
		{
			MovePlayersToStartRestaurant.<>c__DisplayClass0_0 CS$<>8__locals1 = default(MovePlayersToStartRestaurant.<>c__DisplayClass0_0);
			CS$<>8__locals1.front_door = base.GetFrontDoor(false);
			Entity entity = base.EntityManager.CreateEntity(new ComponentType[] { typeof(CPlayerSpawnLocation) });
			base.EntityManager.SetComponentData<CPlayerSpawnLocation>(entity, new CPlayerSpawnLocation
			{
				Index = -1,
				Location = CS$<>8__locals1.front_door
			});
			ForEachLambdaJobDescription entities = base.Entities;
			MovePlayersToStartRestaurant.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(MovePlayersToStartRestaurant.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = MovePlayersToStartRestaurant.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<MovePlayersToStartRestaurant.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
		}

		// Token: 0x060003E8 RID: 1000 RVA: 0x00012388 File Offset: 0x00010588
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = MovePlayersToStartRestaurant.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			MovePlayersToStartRestaurant.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(MovePlayersToStartRestaurant.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x060003E9 RID: 1001 RVA: 0x000123C0 File Offset: 0x000105C0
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

		// Token: 0x040002B9 RID: 697
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x040002BA RID: 698
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x02000128 RID: 296
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x060003EC RID: 1004 RVA: 0x00012433 File Offset: 0x00010633
			internal void OriginalLambdaBody(Entity e, ref CPosition pos, in CPlayer player)
			{
				pos.Position = this.front_door;
				pos.ForceSnap = true;
			}

			// Token: 0x060003ED RID: 1005 RVA: 0x00012448 File Offset: 0x00010648
			public void ReadFromDisplayClass(ref MovePlayersToStartRestaurant.<>c__DisplayClass0_0 displayClass)
			{
				this.front_door = displayClass.front_door;
			}

			// Token: 0x060003EE RID: 1006 RVA: 0x00012456 File Offset: 0x00010656
			public void WriteToDisplayClass(ref MovePlayersToStartRestaurant.<>c__DisplayClass0_0 displayClass)
			{
				displayClass.front_door = this.front_door;
			}

			// Token: 0x060003EF RID: 1007 RVA: 0x00012464 File Offset: 0x00010664
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				MovePlayersToStartRestaurant.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x060003F0 RID: 1008 RVA: 0x000124A8 File Offset: 0x000106A8
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref MovePlayersToStartRestaurant.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_pos.For(i), runtimes.runtime_player.For(i));
				}
			}

			// Token: 0x060003F1 RID: 1009 RVA: 0x0001251B File Offset: 0x0001071B
			public void ScheduleTimeInitialize(MovePlayersToStartRestaurant componentSystem, ref MovePlayersToStartRestaurant.<>c__DisplayClass0_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x060003F2 RID: 1010 RVA: 0x00012534 File Offset: 0x00010734
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref MovePlayersToStartRestaurant.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<MovePlayersToStartRestaurant.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x040002BC RID: 700
			public Vector3 front_door;

			// Token: 0x040002BD RID: 701
			private MovePlayersToStartRestaurant.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x040002BE RID: 702
			[NativeDisableUnsafePtrRestriction]
			private unsafe MovePlayersToStartRestaurant.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x040002BF RID: 703
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x02000129 RID: 297
			private struct LambdaParameterValueProviders
			{
				// Token: 0x060003F3 RID: 1011 RVA: 0x00012555 File Offset: 0x00010755
				public void ScheduleTimeInitialize(MovePlayersToStartRestaurant componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_pos.ScheduleTimeInitialize(componentSystem, false);
					this.forParameter_player.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x060003F4 RID: 1012 RVA: 0x00012580 File Offset: 0x00010780
				public MovePlayersToStartRestaurant.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new MovePlayersToStartRestaurant.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_pos = this.forParameter_pos.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_player = this.forParameter_player.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x040002C0 RID: 704
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x040002C1 RID: 705
				private LambdaParameterValueProvider_IComponentData<CPosition> forParameter_pos;

				// Token: 0x040002C2 RID: 706
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CPlayer> forParameter_player;

				// Token: 0x0200012A RID: 298
				public struct Runtimes
				{
					// Token: 0x040002C3 RID: 707
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x040002C4 RID: 708
					public LambdaParameterValueProvider_IComponentData<CPosition>.Runtime runtime_pos;

					// Token: 0x040002C5 RID: 709
					public LambdaParameterValueProvider_IComponentData<CPlayer>.Runtime runtime_player;
				}
			}
		}
	}
}
