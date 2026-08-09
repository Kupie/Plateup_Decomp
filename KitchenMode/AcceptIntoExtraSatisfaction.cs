using System;
using KitchenData;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x020003F4 RID: 1012
	public class AcceptIntoExtraSatisfaction : TransferAcceptSystem
	{
		// Token: 0x06000B23 RID: 2851 RVA: 0x0002DB5C File Offset: 0x0002BD5C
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

		// Token: 0x06000B24 RID: 2852 RVA: 0x0002DBA0 File Offset: 0x0002BDA0
		protected override void OnUpdate()
		{
			AcceptIntoExtraSatisfaction.<>c__DisplayClass1_0 CS$<>8__locals1 = default(AcceptIntoExtraSatisfaction.<>c__DisplayClass1_0);
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.ctx = EntityContext.WithTemporaryBuffer(base.EntityManager);
			try
			{
				base.GetOrCreate<SGlobalStatusList>();
				ForEachLambdaJobDescription entities = base.Entities;
				AcceptIntoExtraSatisfaction.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(AcceptIntoExtraSatisfaction.<>c__DisplayClass_OnUpdate_LambdaJob0);
				<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = AcceptIntoExtraSatisfaction.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
				this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<AcceptIntoExtraSatisfaction.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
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

		// Token: 0x06000B25 RID: 2853 RVA: 0x0002DC88 File Offset: 0x0002BE88
		public override void AcceptTransfer(Entity proposal_entity, Entity acceptance, EntityContext ctx, out Entity return_item)
		{
			return_item = default(Entity);
			COrderAcceptance corderAcceptance;
			if (!base.Require<COrderAcceptance>(acceptance, out corderAcceptance))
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
			if (corderAcceptance.OrderIndex < 0 || corderAcceptance.OrderIndex >= dynamicBuffer.Length)
			{
				return;
			}
			CWaitingForItem cwaitingForItem = dynamicBuffer[corderAcceptance.OrderIndex];
			cwaitingForItem.ExtraSatisfied = true;
			dynamicBuffer[corderAcceptance.OrderIndex] = cwaitingForItem;
			Item item;
			if (!GameData.Main.TryGet<Item>(citemTransferProposal.ItemData.ID, out item, false))
			{
				return;
			}
			if (item.IsConsumedByCustomer)
			{
				ctx.Destroy(citemTransferProposal.Item);
				return_item = corderAcceptance.Leftovers;
				return;
			}
			return_item = citemTransferProposal.Item;
		}

		// Token: 0x06000B27 RID: 2855 RVA: 0x0002DD6D File Offset: 0x0002BF6D
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = AcceptIntoExtraSatisfaction.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			AcceptIntoExtraSatisfaction.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(AcceptIntoExtraSatisfaction.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000B28 RID: 2856 RVA: 0x0002DDA4 File Offset: 0x0002BFA4
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadWrite<CItemTransferProposal>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x04000A9B RID: 2715
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000A9C RID: 2716
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x020003F6 RID: 1014
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000B2B RID: 2859 RVA: 0x0002DE1C File Offset: 0x0002C01C
			internal void OriginalLambdaBody(Entity e, ref CItemTransferProposal proposal)
			{
				if (proposal.Status == ItemTransferStatus.Pruned)
				{
					return;
				}
				if ((proposal.Flags & TransferFlags.RequireMerge) != TransferFlags.Null)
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
				this.<>4__this.GetOrDefault<CCustomerSettings>(coccupiedByGroup);
				CProposalForMember cproposalForMember;
				bool flag = this.<>4__this.Require<CProposalForMember>(e, out cproposalForMember);
				for (int i = 0; i < dynamicBuffer.Length; i++)
				{
					CWaitingForItem cwaitingForItem = dynamicBuffer[i];
					if (cwaitingForItem.Satisfied && cwaitingForItem.ExtraRequested && !cwaitingForItem.ExtraSatisfied && (!flag || cwaitingForItem.MemberIndex == cproposalForMember.MemberIndex))
					{
						bool flag2 = this.<>4__this.Has<CSatisfyAnyOrder>(proposal.Item);
						Item item;
						if ((flag2 || cwaitingForItem.Extra == proposal.ItemData.ID) && GameData.Main.TryGet<Item>(proposal.ItemData.ID, out item, false))
						{
							Entity entity = this.<>4__this.Accept(this.ctx, e, TransferFlags.OrderSatisfaction);
							this.ctx.Set<COrderAcceptance>(entity, new COrderAcceptance
							{
								OrderIndex = i,
								MemberIndex = cwaitingForItem.MemberIndex,
								MaxSharers = 0,
								DeliveredItem = item.ID,
								CreditDish = ((item.CreditSourceDish != null) ? item.CreditSourceDish.ID : cwaitingForItem.SourceMenuItem),
								Group = coccupiedByGroup,
								TableSet = proposalTableSet,
								ProvidedSide = 0,
								AlwaysSatisfyAnything = flag2,
								Source = proposal.Source,
								Leftovers = default(Entity),
								IsExtraSatisfaction = true
							});
							this.ctx.Set<CTransferRequiresUnblockedEntity>(entity, new CTransferRequiresUnblockedEntity
							{
								Entity = coccupiedByGroup
							});
						}
					}
				}
			}

			// Token: 0x06000B2C RID: 2860 RVA: 0x0002E039 File Offset: 0x0002C239
			public void ReadFromDisplayClass(ref AcceptIntoExtraSatisfaction.<>c__DisplayClass1_0 displayClass)
			{
				this.<>4__this = displayClass.<>4__this;
				this.ctx = displayClass.ctx;
			}

			// Token: 0x06000B2D RID: 2861 RVA: 0x0002E053 File Offset: 0x0002C253
			public void WriteToDisplayClass(ref AcceptIntoExtraSatisfaction.<>c__DisplayClass1_0 displayClass)
			{
				displayClass.<>4__this = this.<>4__this;
				displayClass.ctx = this.ctx;
			}

			// Token: 0x06000B2E RID: 2862 RVA: 0x0002E070 File Offset: 0x0002C270
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				AcceptIntoExtraSatisfaction.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000B2F RID: 2863 RVA: 0x0002E0B4 File Offset: 0x0002C2B4
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref AcceptIntoExtraSatisfaction.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_proposal.For(i));
				}
			}

			// Token: 0x06000B30 RID: 2864 RVA: 0x0002E118 File Offset: 0x0002C318
			public void ScheduleTimeInitialize(AcceptIntoExtraSatisfaction componentSystem, ref AcceptIntoExtraSatisfaction.<>c__DisplayClass1_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x06000B31 RID: 2865 RVA: 0x0002E130 File Offset: 0x0002C330
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref AcceptIntoExtraSatisfaction.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<AcceptIntoExtraSatisfaction.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000A9F RID: 2719
			public AcceptIntoExtraSatisfaction <>4__this;

			// Token: 0x04000AA0 RID: 2720
			public EntityContext ctx;

			// Token: 0x04000AA1 RID: 2721
			private AcceptIntoExtraSatisfaction.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000AA2 RID: 2722
			[NativeDisableUnsafePtrRestriction]
			private unsafe AcceptIntoExtraSatisfaction.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000AA3 RID: 2723
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x020003F7 RID: 1015
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000B32 RID: 2866 RVA: 0x0002E151 File Offset: 0x0002C351
				public void ScheduleTimeInitialize(AcceptIntoExtraSatisfaction componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_proposal.ScheduleTimeInitialize(componentSystem, false);
				}

				// Token: 0x06000B33 RID: 2867 RVA: 0x0002E170 File Offset: 0x0002C370
				public AcceptIntoExtraSatisfaction.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new AcceptIntoExtraSatisfaction.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_proposal = this.forParameter_proposal.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000AA4 RID: 2724
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000AA5 RID: 2725
				private LambdaParameterValueProvider_IComponentData<CItemTransferProposal> forParameter_proposal;

				// Token: 0x020003F8 RID: 1016
				public struct Runtimes
				{
					// Token: 0x04000AA6 RID: 2726
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000AA7 RID: 2727
					public LambdaParameterValueProvider_IComponentData<CItemTransferProposal>.Runtime runtime_proposal;
				}
			}
		}
	}
}
