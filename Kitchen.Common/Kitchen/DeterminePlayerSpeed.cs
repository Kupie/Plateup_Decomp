using System;
using Kitchen.Layouts;
using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x020003CD RID: 973
	public class DeterminePlayerSpeed : GenericSystemBase
	{
		// Token: 0x06000ACC RID: 2764 RVA: 0x0002F780 File Offset: 0x0002D980
		protected override void Initialise()
		{
			base.Initialise();
			this.SlowPlayer = base.GetEntityQuery(new EntityQueryDesc[] { new QueryHelper().All(new ComponentType[]
			{
				typeof(CPosition),
				typeof(CSlowPlayer)
			}).None(new ComponentType[] { typeof(CToolInUse) }) });
			this.SlowPlayerTools = base.GetEntityQuery(new ComponentType[]
			{
				typeof(CToolInUse),
				typeof(CSlowPlayer)
			});
		}

		// Token: 0x06000ACD RID: 2765 RVA: 0x0002F848 File Offset: 0x0002DA48
		protected override void OnUpdate()
		{
			DeterminePlayerSpeed.<>c__DisplayClass3_0 CS$<>8__locals1 = default(DeterminePlayerSpeed.<>c__DisplayClass3_0);
			CS$<>8__locals1.<>4__this = this;
			if (!base.Has<SLayout>())
			{
				return;
			}
			CS$<>8__locals1.slowers = this.SlowPlayer.ToEntityArray(Allocator.TempJob);
			try
			{
				CS$<>8__locals1.slower_tools = this.SlowPlayerTools.ToEntityArray(Allocator.TempJob);
				try
				{
					ForEachLambdaJobDescription entities = base.Entities;
					DeterminePlayerSpeed.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(DeterminePlayerSpeed.<>c__DisplayClass_OnUpdate_LambdaJob0);
					<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
					base.CompleteDependency();
					EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
					InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = DeterminePlayerSpeed.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
					this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
					try
					{
						InternalCompilerInterface.RunJobChunk<DeterminePlayerSpeed.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
					}
					finally
					{
						this.<>OnUpdate_LambdaJob0_profilerMarker.End();
					}
					<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
				}
				finally
				{
					((IDisposable)CS$<>8__locals1.slower_tools).Dispose();
				}
			}
			finally
			{
				((IDisposable)CS$<>8__locals1.slowers).Dispose();
			}
		}

		// Token: 0x06000ACF RID: 2767 RVA: 0x0002F978 File Offset: 0x0002DB78
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = DeterminePlayerSpeed.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			DeterminePlayerSpeed.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(DeterminePlayerSpeed.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000AD0 RID: 2768 RVA: 0x0002F9B0 File Offset: 0x0002DBB0
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadWrite<CPlayer>(),
				ComponentType.ReadOnly<CPosition>(),
				ComponentType.ReadOnly<CItemHolder>(),
				ComponentType.ReadOnly<CShoeEffect>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x040009BD RID: 2493
		private EntityQuery SlowPlayer;

		// Token: 0x040009BE RID: 2494
		private EntityQuery SlowPlayerTools;

		// Token: 0x040009BF RID: 2495
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x040009C0 RID: 2496
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x020003CF RID: 975
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000AD3 RID: 2771 RVA: 0x0002FA58 File Offset: 0x0002DC58
			internal void OriginalLambdaBody(Entity e, ref CPlayer player, in CPosition position, in CItemHolder holding, in CShoeEffect shoes)
			{
				CLayoutRoomTile tile = this.<>4__this.TileManager.GetTile(position);
				bool flag = this._ComponentDataFromEntity_CHeldAppliance_0.HasComponent(holding.HeldItem);
				CSlowPlayer cslowPlayer;
				float num = (this.<>4__this.Require<CSlowPlayer>(holding.HeldItem, out cslowPlayer) ? cslowPlayer.Factor : 1f);
				player.Speed = num * ((flag && LayoutHelpers.IsInside(tile.Type, false)) ? 0.75f : 1f);
				player.Speed *= 1f + shoes.SpeedModifier;
				foreach (Entity entity in this.slower_tools)
				{
					if (this._ComponentDataFromEntity_CToolInUse_1[entity].User == e)
					{
						CSlowPlayer cslowPlayer2 = this._ComponentDataFromEntity_CSlowPlayer_2[entity];
						player.Speed *= cslowPlayer2.Factor;
					}
				}
				foreach (Entity entity2 in this.slowers)
				{
					CPosition cposition = this._ComponentDataFromEntity_CPosition_3[entity2];
					CSlowPlayer cslowPlayer3 = this._ComponentDataFromEntity_CSlowPlayer_2[entity2];
					if ((!shoes.IgnoreMess || cslowPlayer3.Factor >= 1f) && (cposition.Position - position).sqrMagnitude < cslowPlayer3.Radius * cslowPlayer3.Radius && (cslowPlayer3.Radius > 100f || this.<>4__this.TileManager.GetRoom(cposition) == tile.RoomID))
					{
						player.Speed *= cslowPlayer3.Factor;
					}
				}
			}

			// Token: 0x06000AD4 RID: 2772 RVA: 0x0002FC5C File Offset: 0x0002DE5C
			public void ReadFromDisplayClass(ref DeterminePlayerSpeed.<>c__DisplayClass3_0 displayClass)
			{
				this.<>4__this = displayClass.<>4__this;
				this.slower_tools = displayClass.slower_tools;
				this.slowers = displayClass.slowers;
			}

			// Token: 0x06000AD5 RID: 2773 RVA: 0x0002FC82 File Offset: 0x0002DE82
			public void WriteToDisplayClass(ref DeterminePlayerSpeed.<>c__DisplayClass3_0 displayClass)
			{
				displayClass.<>4__this = this.<>4__this;
				displayClass.slower_tools = this.slower_tools;
				displayClass.slowers = this.slowers;
			}

			// Token: 0x06000AD6 RID: 2774 RVA: 0x0002FCA8 File Offset: 0x0002DEA8
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				DeterminePlayerSpeed.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000AD7 RID: 2775 RVA: 0x0002FCEC File Offset: 0x0002DEEC
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref DeterminePlayerSpeed.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_player.For(i), runtimes.runtime_position.For(i), runtimes.runtime_holding.For(i), runtimes.runtime_shoes.For(i));
				}
			}

			// Token: 0x06000AD8 RID: 2776 RVA: 0x0002FD80 File Offset: 0x0002DF80
			public void ScheduleTimeInitialize(DeterminePlayerSpeed componentSystem, ref DeterminePlayerSpeed.<>c__DisplayClass3_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
				this._ComponentDataFromEntity_CHeldAppliance_0 = componentSystem.GetComponentDataFromEntity<CHeldAppliance>(true);
				this._ComponentDataFromEntity_CToolInUse_1 = componentSystem.GetComponentDataFromEntity<CToolInUse>(true);
				this._ComponentDataFromEntity_CSlowPlayer_2 = componentSystem.GetComponentDataFromEntity<CSlowPlayer>(true);
				this._ComponentDataFromEntity_CPosition_3 = componentSystem.GetComponentDataFromEntity<CPosition>(true);
			}

			// Token: 0x06000AD9 RID: 2777 RVA: 0x0002FDD8 File Offset: 0x0002DFD8
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref DeterminePlayerSpeed.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<DeterminePlayerSpeed.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x040009C4 RID: 2500
			public DeterminePlayerSpeed <>4__this;

			// Token: 0x040009C5 RID: 2501
			public NativeArray<Entity> slower_tools;

			// Token: 0x040009C6 RID: 2502
			public NativeArray<Entity> slowers;

			// Token: 0x040009C7 RID: 2503
			[NoAlias]
			[ReadOnly]
			private ComponentDataFromEntity<CHeldAppliance> _ComponentDataFromEntity_CHeldAppliance_0;

			// Token: 0x040009C8 RID: 2504
			[ReadOnly]
			[NoAlias]
			private ComponentDataFromEntity<CToolInUse> _ComponentDataFromEntity_CToolInUse_1;

			// Token: 0x040009C9 RID: 2505
			[NoAlias]
			[ReadOnly]
			private ComponentDataFromEntity<CSlowPlayer> _ComponentDataFromEntity_CSlowPlayer_2;

			// Token: 0x040009CA RID: 2506
			[NoAlias]
			[ReadOnly]
			private ComponentDataFromEntity<CPosition> _ComponentDataFromEntity_CPosition_3;

			// Token: 0x040009CB RID: 2507
			private DeterminePlayerSpeed.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x040009CC RID: 2508
			[NativeDisableUnsafePtrRestriction]
			private unsafe DeterminePlayerSpeed.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x040009CD RID: 2509
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x020003D0 RID: 976
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000ADA RID: 2778 RVA: 0x0002FDFC File Offset: 0x0002DFFC
				public void ScheduleTimeInitialize(DeterminePlayerSpeed componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_player.ScheduleTimeInitialize(componentSystem, false);
					this.forParameter_position.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_holding.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_shoes.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x06000ADB RID: 2779 RVA: 0x0002FE4C File Offset: 0x0002E04C
				public DeterminePlayerSpeed.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new DeterminePlayerSpeed.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_player = this.forParameter_player.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_position = this.forParameter_position.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_holding = this.forParameter_holding.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_shoes = this.forParameter_shoes.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x040009CE RID: 2510
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x040009CF RID: 2511
				private LambdaParameterValueProvider_IComponentData<CPlayer> forParameter_player;

				// Token: 0x040009D0 RID: 2512
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CPosition> forParameter_position;

				// Token: 0x040009D1 RID: 2513
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CItemHolder> forParameter_holding;

				// Token: 0x040009D2 RID: 2514
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CShoeEffect> forParameter_shoes;

				// Token: 0x020003D1 RID: 977
				public struct Runtimes
				{
					// Token: 0x040009D3 RID: 2515
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x040009D4 RID: 2516
					public LambdaParameterValueProvider_IComponentData<CPlayer>.Runtime runtime_player;

					// Token: 0x040009D5 RID: 2517
					public LambdaParameterValueProvider_IComponentData<CPosition>.Runtime runtime_position;

					// Token: 0x040009D6 RID: 2518
					public LambdaParameterValueProvider_IComponentData<CItemHolder>.Runtime runtime_holding;

					// Token: 0x040009D7 RID: 2519
					public LambdaParameterValueProvider_IComponentData<CShoeEffect>.Runtime runtime_shoes;
				}
			}
		}
	}
}
