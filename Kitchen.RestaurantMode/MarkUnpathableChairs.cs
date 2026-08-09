using System;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;
using UnityEngine.AI;

namespace Kitchen
{
	// Token: 0x02000281 RID: 641
	[UpdateInGroup(typeof(TableUpdatesGroup))]
	[UpdateBefore(typeof(AssembleTableSets))]
	public class MarkUnpathableChairs : RestaurantTableUpdateSystem
	{
		// Token: 0x060007A6 RID: 1958 RVA: 0x00025FB0 File Offset: 0x000241B0
		protected override void OnUpdate()
		{
			MarkUnpathableChairs.<>c__DisplayClass1_0 CS$<>8__locals1 = default(MarkUnpathableChairs.<>c__DisplayClass1_0);
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.spec = this._SingletonEntityQuery_SPerformTableUpdate_64.GetSingleton<SPerformTableUpdate>();
			if (!CS$<>8__locals1.spec.EnforcePaths)
			{
				return;
			}
			ForEachLambdaJobDescription entities = base.Entities;
			MarkUnpathableChairs.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(MarkUnpathableChairs.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = MarkUnpathableChairs.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<MarkUnpathableChairs.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
		}

		// Token: 0x060007A8 RID: 1960 RVA: 0x000260A0 File Offset: 0x000242A0
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = MarkUnpathableChairs.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			MarkUnpathableChairs.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(MarkUnpathableChairs.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			this._SingletonEntityQuery_SPerformTableUpdate_64 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadOnly<SPerformTableUpdate>() });
		}

		// Token: 0x060007A9 RID: 1961 RVA: 0x00026108 File Offset: 0x00024308
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadWrite<CApplianceGhostChair>(),
				ComponentType.ReadOnly<CPosition>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x04000654 RID: 1620
		private NavMeshPath Path = new NavMeshPath();

		// Token: 0x04000655 RID: 1621
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000656 RID: 1622
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x04000657 RID: 1623
		[ReadOnly]
		private EntityQuery _SingletonEntityQuery_SPerformTableUpdate_64;

		// Token: 0x02000283 RID: 643
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x060007AC RID: 1964 RVA: 0x00026190 File Offset: 0x00024390
			internal void OriginalLambdaBody(Entity e, ref CApplianceGhostChair ghost, in CPosition pos)
			{
				NavMesh.CalculatePath(this.spec.PathingSource, pos, -1, this.<>4__this.Path);
				ghost.IsPathable = this.<>4__this.Path.status == NavMeshPathStatus.PathComplete;
			}

			// Token: 0x060007AD RID: 1965 RVA: 0x000261DE File Offset: 0x000243DE
			public void ReadFromDisplayClass(ref MarkUnpathableChairs.<>c__DisplayClass1_0 displayClass)
			{
				this.spec = displayClass.spec;
				this.<>4__this = displayClass.<>4__this;
			}

			// Token: 0x060007AE RID: 1966 RVA: 0x000261F8 File Offset: 0x000243F8
			public void WriteToDisplayClass(ref MarkUnpathableChairs.<>c__DisplayClass1_0 displayClass)
			{
				displayClass.spec = this.spec;
				displayClass.<>4__this = this.<>4__this;
			}

			// Token: 0x060007AF RID: 1967 RVA: 0x00026214 File Offset: 0x00024414
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				MarkUnpathableChairs.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x060007B0 RID: 1968 RVA: 0x00026258 File Offset: 0x00024458
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref MarkUnpathableChairs.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_ghost.For(i), runtimes.runtime_pos.For(i));
				}
			}

			// Token: 0x060007B1 RID: 1969 RVA: 0x000262CB File Offset: 0x000244CB
			public void ScheduleTimeInitialize(MarkUnpathableChairs componentSystem, ref MarkUnpathableChairs.<>c__DisplayClass1_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x060007B2 RID: 1970 RVA: 0x000262E4 File Offset: 0x000244E4
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref MarkUnpathableChairs.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<MarkUnpathableChairs.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x0400065A RID: 1626
			public SPerformTableUpdate spec;

			// Token: 0x0400065B RID: 1627
			public MarkUnpathableChairs <>4__this;

			// Token: 0x0400065C RID: 1628
			private MarkUnpathableChairs.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x0400065D RID: 1629
			[NativeDisableUnsafePtrRestriction]
			private unsafe MarkUnpathableChairs.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x0400065E RID: 1630
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x02000284 RID: 644
			private struct LambdaParameterValueProviders
			{
				// Token: 0x060007B3 RID: 1971 RVA: 0x00026305 File Offset: 0x00024505
				public void ScheduleTimeInitialize(MarkUnpathableChairs componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_ghost.ScheduleTimeInitialize(componentSystem, false);
					this.forParameter_pos.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x060007B4 RID: 1972 RVA: 0x00026330 File Offset: 0x00024530
				public MarkUnpathableChairs.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new MarkUnpathableChairs.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_ghost = this.forParameter_ghost.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_pos = this.forParameter_pos.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x0400065F RID: 1631
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000660 RID: 1632
				private LambdaParameterValueProvider_IComponentData<CApplianceGhostChair> forParameter_ghost;

				// Token: 0x04000661 RID: 1633
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CPosition> forParameter_pos;

				// Token: 0x02000285 RID: 645
				public struct Runtimes
				{
					// Token: 0x04000662 RID: 1634
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000663 RID: 1635
					public LambdaParameterValueProvider_IComponentData<CApplianceGhostChair>.Runtime runtime_ghost;

					// Token: 0x04000664 RID: 1636
					public LambdaParameterValueProvider_IComponentData<CPosition>.Runtime runtime_pos;
				}
			}
		}
	}
}
