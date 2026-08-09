using System;
using System.Runtime.InteropServices;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x0200029D RID: 669
	[UpdateInGroup(typeof(ItemTransferLatePrune), OrderLast = true)]
	public class PruneByInteraction : GenericSystemBase
	{
		// Token: 0x0600082D RID: 2093 RVA: 0x00021C88 File Offset: 0x0001FE88
		protected override void OnUpdate()
		{
			ForEachLambdaJobDescription entities = base.Entities;
			PruneByInteraction.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(PruneByInteraction.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = PruneByInteraction.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<PruneByInteraction.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
		}

		// Token: 0x06000830 RID: 2096 RVA: 0x00021E08 File Offset: 0x00020008
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = PruneByInteraction.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			PruneByInteraction.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(PruneByInteraction.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000831 RID: 2097 RVA: 0x00021E40 File Offset: 0x00020040
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadWrite<CItemTransferProposal>(),
				ComponentType.ReadOnly<CInteractionTransferProposal>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x040006FD RID: 1789
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x040006FE RID: 1790
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x0200029E RID: 670
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000832 RID: 2098 RVA: 0x00021EB3 File Offset: 0x000200B3
			public void OriginalLambdaBody(Entity e, ref CItemTransferProposal proposal, [In] ref CInteractionTransferProposal interaction_transfer_proposal)
			{
				this.hostInstance.<OnUpdate>b__0_0(e, ref proposal, in interaction_transfer_proposal);
			}

			// Token: 0x06000833 RID: 2099 RVA: 0x00021ECC File Offset: 0x000200CC
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				PruneByInteraction.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000834 RID: 2100 RVA: 0x00021F10 File Offset: 0x00020110
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref PruneByInteraction.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_proposal.For(i), runtimes.runtime_interaction_transfer_proposal.For(i));
				}
			}

			// Token: 0x06000835 RID: 2101 RVA: 0x00021F83 File Offset: 0x00020183
			public void ScheduleTimeInitialize(PruneByInteraction componentSystem)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.hostInstance = componentSystem;
			}

			// Token: 0x06000836 RID: 2102 RVA: 0x00021F9C File Offset: 0x0002019C
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref PruneByInteraction.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<PruneByInteraction.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x040006FF RID: 1791
			public PruneByInteraction hostInstance;

			// Token: 0x04000700 RID: 1792
			private PruneByInteraction.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000701 RID: 1793
			[NativeDisableUnsafePtrRestriction]
			private unsafe PruneByInteraction.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000702 RID: 1794
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x0200029F RID: 671
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000837 RID: 2103 RVA: 0x00021FBD File Offset: 0x000201BD
				public void ScheduleTimeInitialize(PruneByInteraction componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_proposal.ScheduleTimeInitialize(componentSystem, false);
					this.forParameter_interaction_transfer_proposal.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x06000838 RID: 2104 RVA: 0x00021FE8 File Offset: 0x000201E8
				public PruneByInteraction.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new PruneByInteraction.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_proposal = this.forParameter_proposal.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_interaction_transfer_proposal = this.forParameter_interaction_transfer_proposal.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000703 RID: 1795
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000704 RID: 1796
				private LambdaParameterValueProvider_IComponentData<CItemTransferProposal> forParameter_proposal;

				// Token: 0x04000705 RID: 1797
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CInteractionTransferProposal> forParameter_interaction_transfer_proposal;

				// Token: 0x020002A0 RID: 672
				public struct Runtimes
				{
					// Token: 0x04000706 RID: 1798
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000707 RID: 1799
					public LambdaParameterValueProvider_IComponentData<CItemTransferProposal>.Runtime runtime_proposal;

					// Token: 0x04000708 RID: 1800
					public LambdaParameterValueProvider_IComponentData<CInteractionTransferProposal>.Runtime runtime_interaction_transfer_proposal;
				}
			}
		}
	}
}
