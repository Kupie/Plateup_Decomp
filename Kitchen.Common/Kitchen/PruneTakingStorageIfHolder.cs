using System;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x020002A9 RID: 681
	[UpdateInGroup(typeof(ItemTransferEarlyPrune))]
	public class PruneTakingStorageIfHolder : GenericSystemBase
	{
		// Token: 0x06000851 RID: 2129 RVA: 0x00022634 File Offset: 0x00020834
		protected override void OnUpdate()
		{
			ForEachLambdaJobDescription entities = base.Entities;
			PruneTakingStorageIfHolder.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(PruneTakingStorageIfHolder.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = PruneTakingStorageIfHolder.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<PruneTakingStorageIfHolder.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
		}

		// Token: 0x06000854 RID: 2132 RVA: 0x00022707 File Offset: 0x00020907
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = PruneTakingStorageIfHolder.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			PruneTakingStorageIfHolder.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(PruneTakingStorageIfHolder.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000855 RID: 2133 RVA: 0x0002273C File Offset: 0x0002093C
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadWrite<CItemTransferProposal>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x0400071D RID: 1821
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x0400071E RID: 1822
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x020002AA RID: 682
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000856 RID: 2134 RVA: 0x0002279F File Offset: 0x0002099F
			public void OriginalLambdaBody(Entity e, ref CItemTransferProposal proposal)
			{
				this.hostInstance.<OnUpdate>b__0_0(e, ref proposal);
			}

			// Token: 0x06000857 RID: 2135 RVA: 0x000227B4 File Offset: 0x000209B4
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				PruneTakingStorageIfHolder.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000858 RID: 2136 RVA: 0x000227F8 File Offset: 0x000209F8
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref PruneTakingStorageIfHolder.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_proposal.For(i));
				}
			}

			// Token: 0x06000859 RID: 2137 RVA: 0x0002285C File Offset: 0x00020A5C
			public void ScheduleTimeInitialize(PruneTakingStorageIfHolder componentSystem)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.hostInstance = componentSystem;
			}

			// Token: 0x0600085A RID: 2138 RVA: 0x00022874 File Offset: 0x00020A74
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref PruneTakingStorageIfHolder.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<PruneTakingStorageIfHolder.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x0400071F RID: 1823
			public PruneTakingStorageIfHolder hostInstance;

			// Token: 0x04000720 RID: 1824
			private PruneTakingStorageIfHolder.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000721 RID: 1825
			[NativeDisableUnsafePtrRestriction]
			private unsafe PruneTakingStorageIfHolder.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000722 RID: 1826
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x020002AB RID: 683
			private struct LambdaParameterValueProviders
			{
				// Token: 0x0600085B RID: 2139 RVA: 0x00022895 File Offset: 0x00020A95
				public void ScheduleTimeInitialize(PruneTakingStorageIfHolder componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_proposal.ScheduleTimeInitialize(componentSystem, false);
				}

				// Token: 0x0600085C RID: 2140 RVA: 0x000228B4 File Offset: 0x00020AB4
				public PruneTakingStorageIfHolder.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new PruneTakingStorageIfHolder.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_proposal = this.forParameter_proposal.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000723 RID: 1827
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000724 RID: 1828
				private LambdaParameterValueProvider_IComponentData<CItemTransferProposal> forParameter_proposal;

				// Token: 0x020002AC RID: 684
				public struct Runtimes
				{
					// Token: 0x04000725 RID: 1829
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000726 RID: 1830
					public LambdaParameterValueProvider_IComponentData<CItemTransferProposal>.Runtime runtime_proposal;
				}
			}
		}
	}
}
