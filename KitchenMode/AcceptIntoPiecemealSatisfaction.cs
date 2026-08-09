using System;
using KitchenData;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x02000402 RID: 1026
	public class AcceptIntoPiecemealSatisfaction : TransferAcceptSystem
	{
		// Token: 0x06000B45 RID: 2885 RVA: 0x0002EA84 File Offset: 0x0002CC84
		public Entity GetProposalTableSet(CItemTransferProposal proposal)
		{
			CPartOfTableSet cpartOfTableSet;
			if (base.Require<CPartOfTableSet>(proposal.Destination, out cpartOfTableSet))
			{
				return cpartOfTableSet.TableSet;
			}
			if (base.Has<CTableSet>(proposal.Destination))
			{
				return proposal.Destination;
			}
			return default(Entity);
		}

		// Token: 0x06000B46 RID: 2886 RVA: 0x0002EAC8 File Offset: 0x0002CCC8
		protected override void OnUpdate()
		{
			AcceptIntoPiecemealSatisfaction.<>c__DisplayClass1_0 CS$<>8__locals1 = default(AcceptIntoPiecemealSatisfaction.<>c__DisplayClass1_0);
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.ctx = EntityContext.WithTemporaryBuffer(base.EntityManager);
			try
			{
				ForEachLambdaJobDescription entities = base.Entities;
				AcceptIntoPiecemealSatisfaction.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(AcceptIntoPiecemealSatisfaction.<>c__DisplayClass_OnUpdate_LambdaJob0);
				<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = AcceptIntoPiecemealSatisfaction.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
				this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<AcceptIntoPiecemealSatisfaction.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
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

		// Token: 0x06000B47 RID: 2887 RVA: 0x0002EBA8 File Offset: 0x0002CDA8
		public override void AcceptTransfer(Entity proposal_entity, Entity acceptance, EntityContext ctx, out Entity return_item)
		{
			return_item = default(Entity);
			CPartialOrderAcceptance cpartialOrderAcceptance;
			if (!base.Require<CPartialOrderAcceptance>(acceptance, out cpartialOrderAcceptance))
			{
				return;
			}
			CItemTransferProposal citemTransferProposal;
			if (!base.Require<CItemTransferProposal>(proposal_entity, out citemTransferProposal))
			{
				return;
			}
			Entity proposalTableSet = this.GetProposalTableSet(citemTransferProposal);
			COccupiedByGroup coccupiedByGroup;
			if (!base.Require<COccupiedByGroup>(proposalTableSet, out coccupiedByGroup))
			{
				return;
			}
			DynamicBuffer<CWaitingForItem> dynamicBuffer;
			if (!base.RequireBuffer<CWaitingForItem>(coccupiedByGroup, out dynamicBuffer))
			{
				return;
			}
			Entity item = dynamicBuffer[cpartialOrderAcceptance.OrderIndex].Item;
			CItem citem;
			if (!base.Require<CItem>(item, out citem))
			{
				return;
			}
			if (!base.Has<COriginalOrderBeforePiecemeal>(item))
			{
				ctx.Set<COriginalOrderBeforePiecemeal>(item, new COriginalOrderBeforePiecemeal
				{
					ItemID = citem.ID,
					OriginalItems = citem.Items
				});
			}
			citem.Items = citem.Items.Without(citemTransferProposal.ItemData.ID, 1);
			ctx.Set<CItem>(item, citem);
			ctx.Destroy(citemTransferProposal.Item);
		}

		// Token: 0x06000B49 RID: 2889 RVA: 0x0002EC8B File Offset: 0x0002CE8B
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = AcceptIntoPiecemealSatisfaction.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			AcceptIntoPiecemealSatisfaction.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(AcceptIntoPiecemealSatisfaction.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000B4A RID: 2890 RVA: 0x0002ECC0 File Offset: 0x0002CEC0
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadWrite<CItemTransferProposal>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x04000ACF RID: 2767
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000AD0 RID: 2768
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x02000404 RID: 1028
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000B4D RID: 2893 RVA: 0x0002ED38 File Offset: 0x0002CF38
			internal void OriginalLambdaBody(Entity e, ref CItemTransferProposal proposal)
			{
				if (proposal.Status == ItemTransferStatus.Pruned)
				{
					return;
				}
				Entity proposalTableSet = this.<>4__this.GetProposalTableSet(proposal);
				COccupiedByGroup coccupiedByGroup;
				if (!this.<>4__this.Require<COccupiedByGroup>(proposalTableSet, out coccupiedByGroup))
				{
					return;
				}
				DynamicBuffer<CWaitingForItem> dynamicBuffer;
				if (!this.<>4__this.RequireBuffer<CWaitingForItem>(coccupiedByGroup, out dynamicBuffer))
				{
					return;
				}
				CProposalForMember cproposalForMember;
				bool flag = this.<>4__this.Require<CProposalForMember>(e, out cproposalForMember);
				CCustomerSettings orDefault = this.<>4__this.GetOrDefault<CCustomerSettings>(coccupiedByGroup);
				for (int i = 0; i < dynamicBuffer.Length; i++)
				{
					CWaitingForItem cwaitingForItem = dynamicBuffer[i];
					ItemGroup itemGroup;
					CItem citem;
					if (!cwaitingForItem.Satisfied && (!flag || cwaitingForItem.MemberIndex == cproposalForMember.MemberIndex) && GameData.Main.TryGet<ItemGroup>(cwaitingForItem.ItemID, out itemGroup, false) && itemGroup.CanBeOrderedPiecemeal && this.<>4__this.Require<CItem>(cwaitingForItem.Item, out citem) && citem.Items.Count > 1 && citem.Items[0] == proposal.ItemData.ID)
					{
						int minimumShare = orDefault.Ordering.MinimumShare;
						Entity entity = this.<>4__this.Accept(this.ctx, e, TransferFlags.OrderSatisfaction | TransferFlags.PartialSatisfaction);
						this.ctx.Set<CPartialOrderAcceptance>(entity, new CPartialOrderAcceptance
						{
							OrderIndex = i,
							MemberIndex = cwaitingForItem.MemberIndex,
							Group = coccupiedByGroup,
							Source = proposal.Source,
							MaxSharers = minimumShare,
							ComponentServed = proposal.ItemData.ID
						});
						this.ctx.Set<CTransferRequiresUnblockedEntity>(entity, new CTransferRequiresUnblockedEntity
						{
							Entity = coccupiedByGroup
						});
						return;
					}
				}
			}

			// Token: 0x06000B4E RID: 2894 RVA: 0x0002EF0F File Offset: 0x0002D10F
			public void ReadFromDisplayClass(ref AcceptIntoPiecemealSatisfaction.<>c__DisplayClass1_0 displayClass)
			{
				this.<>4__this = displayClass.<>4__this;
				this.ctx = displayClass.ctx;
			}

			// Token: 0x06000B4F RID: 2895 RVA: 0x0002EF29 File Offset: 0x0002D129
			public void WriteToDisplayClass(ref AcceptIntoPiecemealSatisfaction.<>c__DisplayClass1_0 displayClass)
			{
				displayClass.<>4__this = this.<>4__this;
				displayClass.ctx = this.ctx;
			}

			// Token: 0x06000B50 RID: 2896 RVA: 0x0002EF44 File Offset: 0x0002D144
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				AcceptIntoPiecemealSatisfaction.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000B51 RID: 2897 RVA: 0x0002EF88 File Offset: 0x0002D188
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref AcceptIntoPiecemealSatisfaction.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_proposal.For(i));
				}
			}

			// Token: 0x06000B52 RID: 2898 RVA: 0x0002EFEC File Offset: 0x0002D1EC
			public void ScheduleTimeInitialize(AcceptIntoPiecemealSatisfaction componentSystem, ref AcceptIntoPiecemealSatisfaction.<>c__DisplayClass1_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x06000B53 RID: 2899 RVA: 0x0002F004 File Offset: 0x0002D204
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref AcceptIntoPiecemealSatisfaction.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<AcceptIntoPiecemealSatisfaction.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000AD3 RID: 2771
			public AcceptIntoPiecemealSatisfaction <>4__this;

			// Token: 0x04000AD4 RID: 2772
			public EntityContext ctx;

			// Token: 0x04000AD5 RID: 2773
			private AcceptIntoPiecemealSatisfaction.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000AD6 RID: 2774
			[NativeDisableUnsafePtrRestriction]
			private unsafe AcceptIntoPiecemealSatisfaction.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000AD7 RID: 2775
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x02000405 RID: 1029
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000B54 RID: 2900 RVA: 0x0002F025 File Offset: 0x0002D225
				public void ScheduleTimeInitialize(AcceptIntoPiecemealSatisfaction componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_proposal.ScheduleTimeInitialize(componentSystem, false);
				}

				// Token: 0x06000B55 RID: 2901 RVA: 0x0002F044 File Offset: 0x0002D244
				public AcceptIntoPiecemealSatisfaction.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new AcceptIntoPiecemealSatisfaction.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_proposal = this.forParameter_proposal.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000AD8 RID: 2776
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000AD9 RID: 2777
				private LambdaParameterValueProvider_IComponentData<CItemTransferProposal> forParameter_proposal;

				// Token: 0x02000406 RID: 1030
				public struct Runtimes
				{
					// Token: 0x04000ADA RID: 2778
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000ADB RID: 2779
					public LambdaParameterValueProvider_IComponentData<CItemTransferProposal>.Runtime runtime_proposal;
				}
			}
		}
	}
}
