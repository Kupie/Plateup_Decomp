using System;
using System.Runtime.InteropServices;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x02000295 RID: 661
	[UpdateInGroup(typeof(ItemTransferEarlyPrune))]
	public class PruneByAutomations : GenericSystemBase
	{
		// Token: 0x06000815 RID: 2069 RVA: 0x00021558 File Offset: 0x0001F758
		protected override void OnUpdate()
		{
			ForEachLambdaJobDescription entities = base.Entities;
			PruneByAutomations.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(PruneByAutomations.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = PruneByAutomations.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				InternalCompilerInterface.RunJobChunk<PruneByAutomations.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
		}

		// Token: 0x06000818 RID: 2072 RVA: 0x00021721 File Offset: 0x0001F921
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = PruneByAutomations.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			PruneByAutomations.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(PruneByAutomations.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000819 RID: 2073 RVA: 0x00021758 File Offset: 0x0001F958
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

		// Token: 0x040006E7 RID: 1767
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x040006E8 RID: 1768
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x02000296 RID: 662
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x0600081A RID: 2074 RVA: 0x000217CB File Offset: 0x0001F9CB
			public void OriginalLambdaBody(Entity e, ref CItemTransferProposal proposal, [In] ref CInteractionTransferProposal interaction)
			{
				this.hostInstance.<OnUpdate>b__0_0(e, ref proposal, in interaction);
			}

			// Token: 0x0600081B RID: 2075 RVA: 0x000217E4 File Offset: 0x0001F9E4
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				PruneByAutomations.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x0600081C RID: 2076 RVA: 0x00021828 File Offset: 0x0001FA28
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref PruneByAutomations.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_proposal.For(i), runtimes.runtime_interaction.For(i));
				}
			}

			// Token: 0x0600081D RID: 2077 RVA: 0x0002189B File Offset: 0x0001FA9B
			public void ScheduleTimeInitialize(PruneByAutomations componentSystem)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.hostInstance = componentSystem;
			}

			// Token: 0x0600081E RID: 2078 RVA: 0x000218B4 File Offset: 0x0001FAB4
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref PruneByAutomations.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<PruneByAutomations.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x040006E9 RID: 1769
			public PruneByAutomations hostInstance;

			// Token: 0x040006EA RID: 1770
			private PruneByAutomations.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x040006EB RID: 1771
			[NativeDisableUnsafePtrRestriction]
			private unsafe PruneByAutomations.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x040006EC RID: 1772
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x02000297 RID: 663
			private struct LambdaParameterValueProviders
			{
				// Token: 0x0600081F RID: 2079 RVA: 0x000218D5 File Offset: 0x0001FAD5
				public void ScheduleTimeInitialize(PruneByAutomations componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_proposal.ScheduleTimeInitialize(componentSystem, false);
					this.forParameter_interaction.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x06000820 RID: 2080 RVA: 0x00021900 File Offset: 0x0001FB00
				public PruneByAutomations.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new PruneByAutomations.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_proposal = this.forParameter_proposal.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_interaction = this.forParameter_interaction.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x040006ED RID: 1773
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x040006EE RID: 1774
				private LambdaParameterValueProvider_IComponentData<CItemTransferProposal> forParameter_proposal;

				// Token: 0x040006EF RID: 1775
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CInteractionTransferProposal> forParameter_interaction;

				// Token: 0x02000298 RID: 664
				public struct Runtimes
				{
					// Token: 0x040006F0 RID: 1776
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x040006F1 RID: 1777
					public LambdaParameterValueProvider_IComponentData<CItemTransferProposal>.Runtime runtime_proposal;

					// Token: 0x040006F2 RID: 1778
					public LambdaParameterValueProvider_IComponentData<CInteractionTransferProposal>.Runtime runtime_interaction;
				}
			}
		}
	}
}
