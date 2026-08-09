using System;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x020002A1 RID: 673
	[UpdateInGroup(typeof(ItemTransferEarlyPrune))]
	public class PruneByLocks : GenericSystemBase
	{
		// Token: 0x06000839 RID: 2105 RVA: 0x00022044 File Offset: 0x00020244
		protected override void OnUpdate()
		{
			ForEachLambdaJobDescription entities = base.Entities;
			PruneByLocks.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(PruneByLocks.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = PruneByLocks.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<PruneByLocks.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
		}

		// Token: 0x0600083C RID: 2108 RVA: 0x00022120 File Offset: 0x00020320
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = PruneByLocks.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			PruneByLocks.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(PruneByLocks.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x0600083D RID: 2109 RVA: 0x00022158 File Offset: 0x00020358
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadWrite<CItemTransferProposal>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x04000709 RID: 1801
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x0400070A RID: 1802
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x020002A2 RID: 674
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x0600083E RID: 2110 RVA: 0x000221BB File Offset: 0x000203BB
			public void OriginalLambdaBody(Entity e, ref CItemTransferProposal proposal)
			{
				this.hostInstance.<OnUpdate>b__0_0(e, ref proposal);
			}

			// Token: 0x0600083F RID: 2111 RVA: 0x000221D0 File Offset: 0x000203D0
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				PruneByLocks.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000840 RID: 2112 RVA: 0x00022214 File Offset: 0x00020414
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref PruneByLocks.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_proposal.For(i));
				}
			}

			// Token: 0x06000841 RID: 2113 RVA: 0x00022278 File Offset: 0x00020478
			public void ScheduleTimeInitialize(PruneByLocks componentSystem)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.hostInstance = componentSystem;
			}

			// Token: 0x06000842 RID: 2114 RVA: 0x00022290 File Offset: 0x00020490
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref PruneByLocks.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<PruneByLocks.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x0400070B RID: 1803
			public PruneByLocks hostInstance;

			// Token: 0x0400070C RID: 1804
			private PruneByLocks.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x0400070D RID: 1805
			[NativeDisableUnsafePtrRestriction]
			private unsafe PruneByLocks.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x0400070E RID: 1806
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x020002A3 RID: 675
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000843 RID: 2115 RVA: 0x000222B1 File Offset: 0x000204B1
				public void ScheduleTimeInitialize(PruneByLocks componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_proposal.ScheduleTimeInitialize(componentSystem, false);
				}

				// Token: 0x06000844 RID: 2116 RVA: 0x000222D0 File Offset: 0x000204D0
				public PruneByLocks.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new PruneByLocks.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_proposal = this.forParameter_proposal.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x0400070F RID: 1807
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000710 RID: 1808
				private LambdaParameterValueProvider_IComponentData<CItemTransferProposal> forParameter_proposal;

				// Token: 0x020002A4 RID: 676
				public struct Runtimes
				{
					// Token: 0x04000711 RID: 1809
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000712 RID: 1810
					public LambdaParameterValueProvider_IComponentData<CItemTransferProposal>.Runtime runtime_proposal;
				}
			}
		}
	}
}
