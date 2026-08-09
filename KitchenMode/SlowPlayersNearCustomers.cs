using System;
using KitchenData;
using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x020006B6 RID: 1718
	[UpdateAfter(typeof(DeterminePlayerSpeed))]
	public class SlowPlayersNearCustomers : GameSystemBase
	{
		// Token: 0x0600135B RID: 4955 RVA: 0x0005339C File Offset: 0x0005159C
		protected override void Initialise()
		{
			base.Initialise();
			this.Customers = base.GetEntityQuery(new ComponentType[]
			{
				typeof(CPosition),
				typeof(CCustomer)
			});
		}

		// Token: 0x0600135C RID: 4956 RVA: 0x000533F0 File Offset: 0x000515F0
		protected override void OnUpdate()
		{
			SlowPlayersNearCustomers.<>c__DisplayClass2_0 CS$<>8__locals1 = default(SlowPlayersNearCustomers.<>c__DisplayClass2_0);
			CS$<>8__locals1.<>4__this = this;
			if (!base.HasStatus(RestaurantStatus.CustomersSlowPlayers))
			{
				return;
			}
			CS$<>8__locals1.customers = this.Customers.ToEntityArray(Allocator.TempJob);
			ForEachLambdaJobDescription entities = base.Entities;
			SlowPlayersNearCustomers.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(SlowPlayersNearCustomers.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = SlowPlayersNearCustomers.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<SlowPlayersNearCustomers.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
			CS$<>8__locals1.customers.Dispose();
		}

		// Token: 0x0600135E RID: 4958 RVA: 0x000534D0 File Offset: 0x000516D0
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = SlowPlayersNearCustomers.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			SlowPlayersNearCustomers.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(SlowPlayersNearCustomers.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x0600135F RID: 4959 RVA: 0x00053508 File Offset: 0x00051708
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadWrite<CPlayer>(),
				ComponentType.ReadOnly<CPosition>(),
				ComponentType.ReadOnly<CItemHolder>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x0400132B RID: 4907
		private EntityQuery Customers;

		// Token: 0x0400132C RID: 4908
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x0400132D RID: 4909
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x020006B8 RID: 1720
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06001362 RID: 4962 RVA: 0x000535A0 File Offset: 0x000517A0
			internal void OriginalLambdaBody(Entity e, ref CPlayer player, in CPosition position, in CItemHolder holding)
			{
				CLayoutRoomTile tile = this.<>4__this.TileManager.GetTile(position);
				foreach (Entity entity in this.customers)
				{
					CPosition cposition = this._ComponentDataFromEntity_CPosition_0[entity];
					if ((cposition.Position - position).sqrMagnitude < 16f && this.<>4__this.TileManager.GetRoom(cposition) == tile.RoomID)
					{
						player.Speed *= 0.5f;
						break;
					}
				}
			}

			// Token: 0x06001363 RID: 4963 RVA: 0x0005366C File Offset: 0x0005186C
			public void ReadFromDisplayClass(ref SlowPlayersNearCustomers.<>c__DisplayClass2_0 displayClass)
			{
				this.<>4__this = displayClass.<>4__this;
				this.customers = displayClass.customers;
			}

			// Token: 0x06001364 RID: 4964 RVA: 0x00053686 File Offset: 0x00051886
			public void WriteToDisplayClass(ref SlowPlayersNearCustomers.<>c__DisplayClass2_0 displayClass)
			{
				displayClass.<>4__this = this.<>4__this;
				displayClass.customers = this.customers;
			}

			// Token: 0x06001365 RID: 4965 RVA: 0x000536A0 File Offset: 0x000518A0
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				SlowPlayersNearCustomers.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06001366 RID: 4966 RVA: 0x000536E4 File Offset: 0x000518E4
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref SlowPlayersNearCustomers.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_player.For(i), runtimes.runtime_position.For(i), runtimes.runtime_holding.For(i));
				}
			}

			// Token: 0x06001367 RID: 4967 RVA: 0x00053766 File Offset: 0x00051966
			public void ScheduleTimeInitialize(SlowPlayersNearCustomers componentSystem, ref SlowPlayersNearCustomers.<>c__DisplayClass2_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
				this._ComponentDataFromEntity_CPosition_0 = componentSystem.GetComponentDataFromEntity<CPosition>(true);
			}

			// Token: 0x06001368 RID: 4968 RVA: 0x0005378C File Offset: 0x0005198C
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref SlowPlayersNearCustomers.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<SlowPlayersNearCustomers.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04001330 RID: 4912
			public SlowPlayersNearCustomers <>4__this;

			// Token: 0x04001331 RID: 4913
			public NativeArray<Entity> customers;

			// Token: 0x04001332 RID: 4914
			[NoAlias]
			[ReadOnly]
			private ComponentDataFromEntity<CPosition> _ComponentDataFromEntity_CPosition_0;

			// Token: 0x04001333 RID: 4915
			private SlowPlayersNearCustomers.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04001334 RID: 4916
			[NativeDisableUnsafePtrRestriction]
			private unsafe SlowPlayersNearCustomers.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04001335 RID: 4917
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x020006B9 RID: 1721
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06001369 RID: 4969 RVA: 0x000537AD File Offset: 0x000519AD
				public void ScheduleTimeInitialize(SlowPlayersNearCustomers componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_player.ScheduleTimeInitialize(componentSystem, false);
					this.forParameter_position.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_holding.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x0600136A RID: 4970 RVA: 0x000537E4 File Offset: 0x000519E4
				public SlowPlayersNearCustomers.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new SlowPlayersNearCustomers.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_player = this.forParameter_player.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_position = this.forParameter_position.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_holding = this.forParameter_holding.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04001336 RID: 4918
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04001337 RID: 4919
				private LambdaParameterValueProvider_IComponentData<CPlayer> forParameter_player;

				// Token: 0x04001338 RID: 4920
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CPosition> forParameter_position;

				// Token: 0x04001339 RID: 4921
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CItemHolder> forParameter_holding;

				// Token: 0x020006BA RID: 1722
				public struct Runtimes
				{
					// Token: 0x0400133A RID: 4922
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x0400133B RID: 4923
					public LambdaParameterValueProvider_IComponentData<CPlayer>.Runtime runtime_player;

					// Token: 0x0400133C RID: 4924
					public LambdaParameterValueProvider_IComponentData<CPosition>.Runtime runtime_position;

					// Token: 0x0400133D RID: 4925
					public LambdaParameterValueProvider_IComponentData<CItemHolder>.Runtime runtime_holding;
				}
			}
		}
	}
}
