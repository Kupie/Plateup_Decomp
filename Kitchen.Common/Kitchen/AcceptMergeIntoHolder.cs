using System;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x02000259 RID: 601
	public class AcceptMergeIntoHolder : TransferAcceptSystem
	{
		// Token: 0x06000738 RID: 1848 RVA: 0x0001DD54 File Offset: 0x0001BF54
		protected override void OnUpdate()
		{
			AcceptMergeIntoHolder.<>c__DisplayClass0_0 CS$<>8__locals1 = default(AcceptMergeIntoHolder.<>c__DisplayClass0_0);
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.ctx = new EntityContext(base.EntityManager);
			ForEachLambdaJobDescription entities = base.Entities;
			AcceptMergeIntoHolder.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(AcceptMergeIntoHolder.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				<>c__DisplayClass_OnUpdate_LambdaJob.Execute(this, entityQuery);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
		}

		// Token: 0x06000739 RID: 1849 RVA: 0x0001DE0C File Offset: 0x0001C00C
		public override void AcceptTransfer(Entity proposal_entity, Entity acceptance, EntityContext ctx, out Entity return_item)
		{
			return_item = default(Entity);
			CItemTransferProposal citemTransferProposal;
			if (!base.Require<CItemTransferProposal>(proposal_entity, out citemTransferProposal))
			{
				return;
			}
			CItemHolder citemHolder;
			if (!base.Require<CItemHolder>(citemTransferProposal.Destination, out citemHolder))
			{
				return;
			}
			CItem citem;
			if (!base.Require<CItem>(citemHolder.HeldItem, out citem))
			{
				return;
			}
			CPreventItemMerge cpreventItemMerge;
			base.Require<CPreventItemMerge>(citemHolder.HeldItem, out cpreventItemMerge);
			Entity entity;
			if (!ctx.AttemptItemMerge(out entity, citemTransferProposal.ItemData.ID, citem, citemTransferProposal.ItemComponents, citem.Items, citemTransferProposal.MergeCondition, cpreventItemMerge.Condition, false))
			{
				return;
			}
			CItem citem2;
			if (ctx.Require<CItem>(entity, out citem2))
			{
				Entity entity2 = default(Entity);
				if (citem2.ID == citem.ID)
				{
					entity2 = citemHolder.HeldItem;
				}
				else if (citem2.ID == citemTransferProposal.ItemType)
				{
					entity2 = citemTransferProposal.Item;
				}
				CSplittableItem csplittableItem;
				CSplittableItem csplittableItem2;
				if (ctx.Require<CSplittableItem>(entity2, out csplittableItem))
				{
					ctx.Set<CSplittableItem>(entity, csplittableItem);
				}
				else if ((cpreventItemMerge.Condition == MergeCondition.OnlyAsFirstSplitElement || citemTransferProposal.MergeCondition == MergeCondition.OnlyAsFirstSplitElement) && ctx.Require<CSplittableItem>(entity, out csplittableItem2))
				{
					csplittableItem2.RemainingCount = 1;
					ctx.Set<CSplittableItem>(entity, csplittableItem2);
				}
			}
			ctx.Destroy(citemHolder.HeldItem);
			ctx.Destroy(citemTransferProposal.Item);
			ctx.Set<CHeldBy>(entity, new CHeldBy
			{
				Holder = citemTransferProposal.Destination
			});
			ctx.Set<CItemHolder>(citemTransferProposal.Destination, new CItemHolder
			{
				HeldItem = entity
			});
		}

		// Token: 0x0600073B RID: 1851 RVA: 0x0001DF81 File Offset: 0x0001C181
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = AcceptMergeIntoHolder.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x0600073C RID: 1852 RVA: 0x0001DFA8 File Offset: 0x0001C1A8
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadWrite<CItemTransferProposal>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x04000645 RID: 1605
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000646 RID: 1606
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x0200025B RID: 603
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0
		{
			// Token: 0x0600073F RID: 1855 RVA: 0x0001E020 File Offset: 0x0001C220
			internal void OriginalLambdaBody(Entity e, ref CItemTransferProposal proposal)
			{
				if (proposal.Status == ItemTransferStatus.Pruned)
				{
					return;
				}
				CItemHolder citemHolder;
				if (!this.<>4__this.Require<CItemHolder>(proposal.Destination, out citemHolder))
				{
					return;
				}
				Entity heldItem = citemHolder.HeldItem;
				Entity entity = default(Entity);
				if (heldItem == entity)
				{
					return;
				}
				CItemHolderFilter citemHolderFilter;
				if (this.<>4__this.Require<CItemHolderFilter>(proposal.Destination, out citemHolderFilter) && citemHolderFilter.NoDirectInsertion)
				{
					return;
				}
				CItem citem;
				if (!this.<>4__this.Require<CItem>(citemHolder.HeldItem, out citem))
				{
					return;
				}
				CItemHolderPreventTransfer citemHolderPreventTransfer;
				if (this.<>4__this.Require<CItemHolderPreventTransfer>(proposal.Destination, out citemHolderPreventTransfer) && citemHolderPreventTransfer.PreventInsertingInto)
				{
					return;
				}
				if (proposal.RefuseMergeWith != 0 && proposal.RefuseMergeWith == citem.ID)
				{
					return;
				}
				if (this.<>4__this.Has<CItemHolderPreventMergeIntoHeld>(proposal.Destination))
				{
					return;
				}
				CPreventItemMerge cpreventItemMerge;
				this.<>4__this.Require<CPreventItemMerge>(citemHolder.HeldItem, out cpreventItemMerge);
				if (!this.ctx.AttemptItemMerge(out entity, proposal.ItemData.ID, citem, proposal.ItemComponents, citem.Items, proposal.MergeCondition, cpreventItemMerge.Condition, true))
				{
					return;
				}
				this.<>4__this.Accept(e, TransferFlags.RequireMerge);
			}

			// Token: 0x06000740 RID: 1856 RVA: 0x0001E140 File Offset: 0x0001C340
			public void ReadFromDisplayClass(ref AcceptMergeIntoHolder.<>c__DisplayClass0_0 displayClass)
			{
				this.<>4__this = displayClass.<>4__this;
				this.ctx = displayClass.ctx;
			}

			// Token: 0x06000741 RID: 1857 RVA: 0x0001E15A File Offset: 0x0001C35A
			public void WriteToDisplayClass(ref AcceptMergeIntoHolder.<>c__DisplayClass0_0 displayClass)
			{
				displayClass.<>4__this = this.<>4__this;
				displayClass.ctx = this.ctx;
			}

			// Token: 0x06000743 RID: 1859 RVA: 0x0001E188 File Offset: 0x0001C388
			public unsafe static void PerformLambda(void* jobStructPtr, void* runtimesPtr, Entity entity)
			{
				ref AcceptMergeIntoHolder.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes ptr = ref UnsafeUtility.AsRef<AcceptMergeIntoHolder.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes>(runtimesPtr);
				Entity entity2 = ptr.runtime_e.For(entity);
				CItemTransferProposal citemTransferProposal2;
				CItemTransferProposal citemTransferProposal = ptr.runtime_proposal.For(entity, out citemTransferProposal2);
				UnsafeUtility.AsRef<AcceptMergeIntoHolder.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobStructPtr).OriginalLambdaBody(entity2, ref citemTransferProposal);
				ptr.runtime_proposal.WriteBack(entity, ref citemTransferProposal, ref citemTransferProposal2);
			}

			// Token: 0x06000744 RID: 1860 RVA: 0x0001E1FC File Offset: 0x0001C3FC
			public unsafe void Execute(ComponentSystemBase componentSystem, EntityQuery query)
			{
				AcceptMergeIntoHolder.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteWithStructuralChanges(componentSystem, query);
				this._runtimes = &runtimes;
				runtimes._entityProvider.IterateEntities((void*)(&this), (void*)this._runtimes, AcceptMergeIntoHolder.<>c__DisplayClass_OnUpdate_LambdaJob0._performLambdaDelegate);
			}

			// Token: 0x06000745 RID: 1861 RVA: 0x0001E245 File Offset: 0x0001C445
			public void ScheduleTimeInitialize(AcceptMergeIntoHolder componentSystem, ref AcceptMergeIntoHolder.<>c__DisplayClass0_0 displayClass)
			{
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x04000649 RID: 1609
			public AcceptMergeIntoHolder <>4__this;

			// Token: 0x0400064A RID: 1610
			public EntityContext ctx;

			// Token: 0x0400064B RID: 1611
			private AcceptMergeIntoHolder.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x0400064C RID: 1612
			[NativeDisableUnsafePtrRestriction]
			private unsafe AcceptMergeIntoHolder.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x0400064D RID: 1613
			public static StructuralChangeEntityProvider.PerformLambdaDelegate _performLambdaDelegate = new StructuralChangeEntityProvider.PerformLambdaDelegate(AcceptMergeIntoHolder.<>c__DisplayClass_OnUpdate_LambdaJob0.PerformLambda);

			// Token: 0x0200025C RID: 604
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000746 RID: 1862 RVA: 0x0001E24E File Offset: 0x0001C44E
				public void ScheduleTimeInitialize(AcceptMergeIntoHolder componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_proposal.ScheduleTimeInitialize(componentSystem, false);
				}

				// Token: 0x06000747 RID: 1863 RVA: 0x0001E26C File Offset: 0x0001C46C
				public AcceptMergeIntoHolder.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteWithStructuralChanges(ComponentSystemBase p0, EntityQuery p1)
				{
					AcceptMergeIntoHolder.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = default(AcceptMergeIntoHolder.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes);
					runtimes._entityProvider.PrepareToExecuteWithStructuralChanges(p0, p1);
					runtimes.runtime_e = this.forParameter_e.PrepareToExecuteWithStructuralChanges(p0, p1);
					runtimes.runtime_proposal = this.forParameter_proposal.PrepareToExecuteWithStructuralChanges(p0, p1);
					return runtimes;
				}

				// Token: 0x0400064E RID: 1614
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x0400064F RID: 1615
				private LambdaParameterValueProvider_IComponentData<CItemTransferProposal> forParameter_proposal;

				// Token: 0x0200025D RID: 605
				public struct Runtimes
				{
					// Token: 0x04000650 RID: 1616
					public StructuralChangeEntityProvider _entityProvider;

					// Token: 0x04000651 RID: 1617
					public LambdaParameterValueProvider_Entity.StructuralChangeRuntime runtime_e;

					// Token: 0x04000652 RID: 1618
					public LambdaParameterValueProvider_IComponentData<CItemTransferProposal>.StructuralChangeRuntime runtime_proposal;
				}
			}
		}
	}
}
