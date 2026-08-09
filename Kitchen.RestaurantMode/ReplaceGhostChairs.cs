using System;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x02000286 RID: 646
	[UpdateInGroup(typeof(TableUpdatesGroup), OrderFirst = true)]
	public class ReplaceGhostChairs : RestaurantTableUpdateSystem
	{
		// Token: 0x060007B5 RID: 1973 RVA: 0x0002638A File Offset: 0x0002458A
		protected override void Initialise()
		{
			base.Initialise();
			base.RequireSingletonForUpdate<SIsDayFirstUpdate>();
		}

		// Token: 0x060007B6 RID: 1974 RVA: 0x00026398 File Offset: 0x00024598
		protected override void OnUpdate()
		{
			ReplaceGhostChairs.<>c__DisplayClass1_0 CS$<>8__locals1 = default(ReplaceGhostChairs.<>c__DisplayClass1_0);
			CS$<>8__locals1.ecb = new EntityCommandBuffer(Allocator.TempJob);
			ForEachLambdaJobDescription entities = base.Entities;
			ReplaceGhostChairs.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(ReplaceGhostChairs.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = ReplaceGhostChairs.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<ReplaceGhostChairs.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
			CS$<>8__locals1.ecb.Playback(base.EntityManager);
			CS$<>8__locals1.ecb.Dispose();
		}

		// Token: 0x060007B8 RID: 1976 RVA: 0x00026468 File Offset: 0x00024668
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = ReplaceGhostChairs.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			ReplaceGhostChairs.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(ReplaceGhostChairs.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x060007B9 RID: 1977 RVA: 0x000264A0 File Offset: 0x000246A0
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadOnly<CApplianceGhostChair>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x04000665 RID: 1637
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000666 RID: 1638
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x02000288 RID: 648
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x060007BC RID: 1980 RVA: 0x00026518 File Offset: 0x00024718
			internal void OriginalLambdaBody(Entity e, in CApplianceGhostChair ghost)
			{
				if (ghost.IsDisabled || !ghost.IsPathable)
				{
					this.ecb.DestroyEntity(e);
					return;
				}
				this.ecb.RemoveComponent<CApplianceGhostChair>(e);
				this.ecb.AddComponent<CLockDuration>(e);
				this.ecb.AddComponent<CApplianceChair>(e);
				this.ecb.AddComponent<CCreateAppliance>(e, new CCreateAppliance
				{
					ID = ghost.ReplaceWith
				});
				this.ecb.AddComponent<CInteractionProxy>(e, new CInteractionProxy
				{
					Target = ghost.Table,
					IsActive = true
				});
			}

			// Token: 0x060007BD RID: 1981 RVA: 0x000265B2 File Offset: 0x000247B2
			public void ReadFromDisplayClass(ref ReplaceGhostChairs.<>c__DisplayClass1_0 displayClass)
			{
				this.ecb = displayClass.ecb;
			}

			// Token: 0x060007BE RID: 1982 RVA: 0x000265C0 File Offset: 0x000247C0
			public void WriteToDisplayClass(ref ReplaceGhostChairs.<>c__DisplayClass1_0 displayClass)
			{
				displayClass.ecb = this.ecb;
			}

			// Token: 0x060007BF RID: 1983 RVA: 0x000265D0 File Offset: 0x000247D0
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				ReplaceGhostChairs.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x060007C0 RID: 1984 RVA: 0x00026614 File Offset: 0x00024814
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref ReplaceGhostChairs.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_ghost.For(i));
				}
			}

			// Token: 0x060007C1 RID: 1985 RVA: 0x00026678 File Offset: 0x00024878
			public void ScheduleTimeInitialize(ReplaceGhostChairs componentSystem, ref ReplaceGhostChairs.<>c__DisplayClass1_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x060007C2 RID: 1986 RVA: 0x00026690 File Offset: 0x00024890
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref ReplaceGhostChairs.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<ReplaceGhostChairs.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000668 RID: 1640
			public EntityCommandBuffer ecb;

			// Token: 0x04000669 RID: 1641
			private ReplaceGhostChairs.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x0400066A RID: 1642
			[NativeDisableUnsafePtrRestriction]
			private unsafe ReplaceGhostChairs.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x0400066B RID: 1643
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x02000289 RID: 649
			private struct LambdaParameterValueProviders
			{
				// Token: 0x060007C3 RID: 1987 RVA: 0x000266B1 File Offset: 0x000248B1
				public void ScheduleTimeInitialize(ReplaceGhostChairs componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_ghost.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x060007C4 RID: 1988 RVA: 0x000266D0 File Offset: 0x000248D0
				public ReplaceGhostChairs.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new ReplaceGhostChairs.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_ghost = this.forParameter_ghost.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x0400066C RID: 1644
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x0400066D RID: 1645
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CApplianceGhostChair> forParameter_ghost;

				// Token: 0x0200028A RID: 650
				public struct Runtimes
				{
					// Token: 0x0400066E RID: 1646
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x0400066F RID: 1647
					public LambdaParameterValueProvider_IComponentData<CApplianceGhostChair>.Runtime runtime_ghost;
				}
			}
		}
	}
}
