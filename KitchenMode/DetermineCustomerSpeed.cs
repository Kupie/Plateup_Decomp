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
	// Token: 0x020003B7 RID: 951
	public class DetermineCustomerSpeed : GameSystemBase
	{
		// Token: 0x06000A40 RID: 2624 RVA: 0x0002A140 File Offset: 0x00028340
		protected override void Initialise()
		{
			base.Initialise();
			this.SlowPlayer = base.GetEntityQuery(new EntityQueryDesc[] { new QueryHelper().All(new ComponentType[]
			{
				typeof(CPosition),
				typeof(CSlowPlayer)
			}).None(new ComponentType[] { typeof(CToolInUse) }) });
		}

		// Token: 0x06000A41 RID: 2625 RVA: 0x0002A1CC File Offset: 0x000283CC
		protected override void OnUpdate()
		{
			DetermineCustomerSpeed.<>c__DisplayClass2_0 CS$<>8__locals1 = default(DetermineCustomerSpeed.<>c__DisplayClass2_0);
			CS$<>8__locals1.<>4__this = this;
			if (!base.Has<SLayout>())
			{
				return;
			}
			if (!base.HasStatus(RestaurantStatus.CustomersGetSlowed))
			{
				return;
			}
			CS$<>8__locals1.slowers = this.SlowPlayer.ToEntityArray(Allocator.TempJob);
			try
			{
				ForEachLambdaJobDescription entities = base.Entities;
				DetermineCustomerSpeed.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(DetermineCustomerSpeed.<>c__DisplayClass_OnUpdate_LambdaJob0);
				<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = DetermineCustomerSpeed.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
				this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<DetermineCustomerSpeed.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
				}
				finally
				{
					this.<>OnUpdate_LambdaJob0_profilerMarker.End();
				}
				<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
			}
			finally
			{
				((IDisposable)CS$<>8__locals1.slowers).Dispose();
			}
		}

		// Token: 0x06000A43 RID: 2627 RVA: 0x0002A2D4 File Offset: 0x000284D4
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = DetermineCustomerSpeed.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			DetermineCustomerSpeed.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(DetermineCustomerSpeed.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000A44 RID: 2628 RVA: 0x0002A30C File Offset: 0x0002850C
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadWrite<CCustomer>(),
				ComponentType.ReadOnly<CPosition>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x040009D6 RID: 2518
		private EntityQuery SlowPlayer;

		// Token: 0x040009D7 RID: 2519
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x040009D8 RID: 2520
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x020003B9 RID: 953
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000A47 RID: 2631 RVA: 0x0002A394 File Offset: 0x00028594
			internal void OriginalLambdaBody(Entity e, ref CCustomer customer, in CPosition position)
			{
				CLayoutRoomTile tile = this.<>4__this.TileManager.GetTile(position);
				customer.Speed = 1f;
				foreach (Entity entity in this.slowers)
				{
					CPosition cposition = this._ComponentDataFromEntity_CPosition_0[entity];
					CSlowPlayer cslowPlayer = this._ComponentDataFromEntity_CSlowPlayer_1[entity];
					if (cslowPlayer.Factor <= 1f && (cposition.Position - position).sqrMagnitude < cslowPlayer.Radius * cslowPlayer.Radius && this.<>4__this.TileManager.GetRoom(cposition) == tile.RoomID)
					{
						customer.Speed *= cslowPlayer.Factor;
					}
				}
			}

			// Token: 0x06000A48 RID: 2632 RVA: 0x0002A498 File Offset: 0x00028698
			public void ReadFromDisplayClass(ref DetermineCustomerSpeed.<>c__DisplayClass2_0 displayClass)
			{
				this.<>4__this = displayClass.<>4__this;
				this.slowers = displayClass.slowers;
			}

			// Token: 0x06000A49 RID: 2633 RVA: 0x0002A4B2 File Offset: 0x000286B2
			public void WriteToDisplayClass(ref DetermineCustomerSpeed.<>c__DisplayClass2_0 displayClass)
			{
				displayClass.<>4__this = this.<>4__this;
				displayClass.slowers = this.slowers;
			}

			// Token: 0x06000A4A RID: 2634 RVA: 0x0002A4CC File Offset: 0x000286CC
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				DetermineCustomerSpeed.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000A4B RID: 2635 RVA: 0x0002A510 File Offset: 0x00028710
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref DetermineCustomerSpeed.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_customer.For(i), runtimes.runtime_position.For(i));
				}
			}

			// Token: 0x06000A4C RID: 2636 RVA: 0x0002A583 File Offset: 0x00028783
			public void ScheduleTimeInitialize(DetermineCustomerSpeed componentSystem, ref DetermineCustomerSpeed.<>c__DisplayClass2_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
				this._ComponentDataFromEntity_CPosition_0 = componentSystem.GetComponentDataFromEntity<CPosition>(true);
				this._ComponentDataFromEntity_CSlowPlayer_1 = componentSystem.GetComponentDataFromEntity<CSlowPlayer>(true);
			}

			// Token: 0x06000A4D RID: 2637 RVA: 0x0002A5B8 File Offset: 0x000287B8
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref DetermineCustomerSpeed.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<DetermineCustomerSpeed.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x040009DB RID: 2523
			public DetermineCustomerSpeed <>4__this;

			// Token: 0x040009DC RID: 2524
			public NativeArray<Entity> slowers;

			// Token: 0x040009DD RID: 2525
			[NoAlias]
			[ReadOnly]
			private ComponentDataFromEntity<CPosition> _ComponentDataFromEntity_CPosition_0;

			// Token: 0x040009DE RID: 2526
			[NoAlias]
			[ReadOnly]
			private ComponentDataFromEntity<CSlowPlayer> _ComponentDataFromEntity_CSlowPlayer_1;

			// Token: 0x040009DF RID: 2527
			private DetermineCustomerSpeed.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x040009E0 RID: 2528
			[NativeDisableUnsafePtrRestriction]
			private unsafe DetermineCustomerSpeed.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x040009E1 RID: 2529
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x020003BA RID: 954
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000A4E RID: 2638 RVA: 0x0002A5D9 File Offset: 0x000287D9
				public void ScheduleTimeInitialize(DetermineCustomerSpeed componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_customer.ScheduleTimeInitialize(componentSystem, false);
					this.forParameter_position.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x06000A4F RID: 2639 RVA: 0x0002A604 File Offset: 0x00028804
				public DetermineCustomerSpeed.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new DetermineCustomerSpeed.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_customer = this.forParameter_customer.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_position = this.forParameter_position.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x040009E2 RID: 2530
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x040009E3 RID: 2531
				private LambdaParameterValueProvider_IComponentData<CCustomer> forParameter_customer;

				// Token: 0x040009E4 RID: 2532
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CPosition> forParameter_position;

				// Token: 0x020003BB RID: 955
				public struct Runtimes
				{
					// Token: 0x040009E5 RID: 2533
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x040009E6 RID: 2534
					public LambdaParameterValueProvider_IComponentData<CCustomer>.Runtime runtime_customer;

					// Token: 0x040009E7 RID: 2535
					public LambdaParameterValueProvider_IComponentData<CPosition>.Runtime runtime_position;
				}
			}
		}
	}
}
