using System;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x0200027D RID: 637
	[UpdateInGroup(typeof(ItemTransferPostResolve))]
	public class UpdateInteractions : GenericSystemBase
	{
		// Token: 0x06000789 RID: 1929 RVA: 0x0001F1DC File Offset: 0x0001D3DC
		protected override void OnUpdate()
		{
			UpdateInteractions.<>c__DisplayClass0_0 CS$<>8__locals1 = default(UpdateInteractions.<>c__DisplayClass0_0);
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.ctx = EntityContext.WithTemporaryBuffer(base.EntityManager);
			try
			{
				ForEachLambdaJobDescription entities = base.Entities;
				UpdateInteractions.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(UpdateInteractions.<>c__DisplayClass_OnUpdate_LambdaJob0);
				<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = UpdateInteractions.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
				this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<UpdateInteractions.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
				}
				finally
				{
					this.<>OnUpdate_LambdaJob0_profilerMarker.End();
				}
				<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
			}
			finally
			{
				((IDisposable)CS$<>8__locals1.ctx).Dispose();
			}
		}

		// Token: 0x0600078B RID: 1931 RVA: 0x0001F2BC File Offset: 0x0001D4BC
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = UpdateInteractions.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			UpdateInteractions.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(UpdateInteractions.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x0600078C RID: 1932 RVA: 0x0001F2F4 File Offset: 0x0001D4F4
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

		// Token: 0x040006BC RID: 1724
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x040006BD RID: 1725
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x0200027F RID: 639
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x0600078F RID: 1935 RVA: 0x0001F37C File Offset: 0x0001D57C
			internal void OriginalLambdaBody(Entity e, ref CItemTransferProposal proposal, in CInteractionTransferProposal interaction_transfer_proposal)
			{
				CAttemptingInteraction cattemptingInteraction;
				if (!this.<>4__this.Require<CAttemptingInteraction>(interaction_transfer_proposal.Interactor, out cattemptingInteraction))
				{
					return;
				}
				if (cattemptingInteraction.Result == InteractionResult.Performed)
				{
					return;
				}
				InteractionResult interactionResult;
				switch (proposal.Status)
				{
				case ItemTransferStatus.Null:
					interactionResult = InteractionResult.None;
					break;
				case ItemTransferStatus.Proposed:
					interactionResult = InteractionResult.None;
					break;
				case ItemTransferStatus.Pruned:
					interactionResult = cattemptingInteraction.Result;
					break;
				case ItemTransferStatus.Accepted:
					interactionResult = InteractionResult.Possible;
					break;
				case ItemTransferStatus.Resolved:
					interactionResult = InteractionResult.Performed;
					break;
				case ItemTransferStatus.Conflicted:
					interactionResult = InteractionResult.Possible;
					break;
				default:
					interactionResult = InteractionResult.None;
					break;
				}
				InteractionResult interactionResult2 = interactionResult;
				if (interactionResult2 == InteractionResult.Performed || interactionResult2 == InteractionResult.Possible)
				{
					cattemptingInteraction.Result = interactionResult2;
				}
				this.ctx.Set<CAttemptingInteraction>(interaction_transfer_proposal.Interactor, cattemptingInteraction);
			}

			// Token: 0x06000790 RID: 1936 RVA: 0x0001F413 File Offset: 0x0001D613
			public void ReadFromDisplayClass(ref UpdateInteractions.<>c__DisplayClass0_0 displayClass)
			{
				this.<>4__this = displayClass.<>4__this;
				this.ctx = displayClass.ctx;
			}

			// Token: 0x06000791 RID: 1937 RVA: 0x0001F42D File Offset: 0x0001D62D
			public void WriteToDisplayClass(ref UpdateInteractions.<>c__DisplayClass0_0 displayClass)
			{
				displayClass.<>4__this = this.<>4__this;
				displayClass.ctx = this.ctx;
			}

			// Token: 0x06000792 RID: 1938 RVA: 0x0001F448 File Offset: 0x0001D648
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				UpdateInteractions.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000793 RID: 1939 RVA: 0x0001F48C File Offset: 0x0001D68C
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref UpdateInteractions.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_proposal.For(i), runtimes.runtime_interaction_transfer_proposal.For(i));
				}
			}

			// Token: 0x06000794 RID: 1940 RVA: 0x0001F4FF File Offset: 0x0001D6FF
			public void ScheduleTimeInitialize(UpdateInteractions componentSystem, ref UpdateInteractions.<>c__DisplayClass0_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x06000795 RID: 1941 RVA: 0x0001F518 File Offset: 0x0001D718
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref UpdateInteractions.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<UpdateInteractions.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x040006C0 RID: 1728
			public UpdateInteractions <>4__this;

			// Token: 0x040006C1 RID: 1729
			public EntityContext ctx;

			// Token: 0x040006C2 RID: 1730
			private UpdateInteractions.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x040006C3 RID: 1731
			[NativeDisableUnsafePtrRestriction]
			private unsafe UpdateInteractions.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x040006C4 RID: 1732
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x02000280 RID: 640
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000796 RID: 1942 RVA: 0x0001F539 File Offset: 0x0001D739
				public void ScheduleTimeInitialize(UpdateInteractions componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_proposal.ScheduleTimeInitialize(componentSystem, false);
					this.forParameter_interaction_transfer_proposal.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x06000797 RID: 1943 RVA: 0x0001F564 File Offset: 0x0001D764
				public UpdateInteractions.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new UpdateInteractions.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_proposal = this.forParameter_proposal.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_interaction_transfer_proposal = this.forParameter_interaction_transfer_proposal.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x040006C5 RID: 1733
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x040006C6 RID: 1734
				private LambdaParameterValueProvider_IComponentData<CItemTransferProposal> forParameter_proposal;

				// Token: 0x040006C7 RID: 1735
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CInteractionTransferProposal> forParameter_interaction_transfer_proposal;

				// Token: 0x02000281 RID: 641
				public struct Runtimes
				{
					// Token: 0x040006C8 RID: 1736
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x040006C9 RID: 1737
					public LambdaParameterValueProvider_IComponentData<CItemTransferProposal>.Runtime runtime_proposal;

					// Token: 0x040006CA RID: 1738
					public LambdaParameterValueProvider_IComponentData<CInteractionTransferProposal>.Runtime runtime_interaction_transfer_proposal;
				}
			}
		}
	}
}
