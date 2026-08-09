using System;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x0200025E RID: 606
	public class AcceptRefillMergeIntoHolder : TransferAcceptSystem
	{
		// Token: 0x06000748 RID: 1864 RVA: 0x0001E2C4 File Offset: 0x0001C4C4
		protected override void OnUpdate()
		{
			new EntityContext(base.EntityManager);
			ForEachLambdaJobDescription entities = base.Entities;
			AcceptRefillMergeIntoHolder.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(AcceptRefillMergeIntoHolder.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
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
		}

		// Token: 0x06000749 RID: 1865 RVA: 0x0001E348 File Offset: 0x0001C548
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
			CSplittableItem csplittableItem;
			bool flag = base.Require<CSplittableItem>(citemTransferProposal.Item, out csplittableItem);
			CSplittableItem csplittableItem2;
			if (!base.Require<CSplittableItem>(citemHolder, out csplittableItem2))
			{
				return;
			}
			if (!flag)
			{
				if (csplittableItem2.RemainingCount >= csplittableItem2.TotalCount)
				{
					return;
				}
				csplittableItem2.RemainingCount++;
				csplittableItem2.RemainingCount = Mathf.Clamp(csplittableItem2.RemainingCount, 0, csplittableItem2.TotalCount);
				ctx.Set<CSplittableItem>(citemHolder, csplittableItem2);
				ctx.Destroy(citemTransferProposal.Item);
				return;
			}
			else
			{
				if (csplittableItem2.RemainingCount >= csplittableItem2.TotalCount)
				{
					return;
				}
				if (csplittableItem.RemainingCount <= 0)
				{
					return;
				}
				int num = csplittableItem2.TotalCount - csplittableItem2.RemainingCount;
				num = Mathf.Clamp(num, 0, csplittableItem.RemainingCount);
				csplittableItem2.RemainingCount += num;
				csplittableItem2.RemainingCount = Mathf.Clamp(csplittableItem2.RemainingCount, 0, csplittableItem2.TotalCount);
				csplittableItem.RemainingCount -= num;
				ctx.Set<CSplittableItem>(citemTransferProposal.Item, csplittableItem);
				ctx.Set<CSplittableItem>(citemHolder, csplittableItem2);
				return_item = citemTransferProposal.Item;
				return;
			}
		}

		// Token: 0x0600074C RID: 1868 RVA: 0x0001E66D File Offset: 0x0001C86D
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = AcceptRefillMergeIntoHolder.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x0600074D RID: 1869 RVA: 0x0001E694 File Offset: 0x0001C894
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadWrite<CItemTransferProposal>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x04000653 RID: 1619
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000654 RID: 1620
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x0200025F RID: 607
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0
		{
			// Token: 0x0600074E RID: 1870 RVA: 0x0001E6F7 File Offset: 0x0001C8F7
			public void OriginalLambdaBody(Entity e, ref CItemTransferProposal proposal)
			{
				this.hostInstance.<OnUpdate>b__0_0(e, ref proposal);
			}

			// Token: 0x06000750 RID: 1872 RVA: 0x0001E720 File Offset: 0x0001C920
			public unsafe static void PerformLambda(void* jobStructPtr, void* runtimesPtr, Entity entity)
			{
				ref AcceptRefillMergeIntoHolder.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes ptr = ref UnsafeUtility.AsRef<AcceptRefillMergeIntoHolder.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes>(runtimesPtr);
				Entity entity2 = ptr.runtime_e.For(entity);
				CItemTransferProposal citemTransferProposal2;
				CItemTransferProposal citemTransferProposal = ptr.runtime_proposal.For(entity, out citemTransferProposal2);
				UnsafeUtility.AsRef<AcceptRefillMergeIntoHolder.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobStructPtr).OriginalLambdaBody(entity2, ref citemTransferProposal);
				ptr.runtime_proposal.WriteBack(entity, ref citemTransferProposal, ref citemTransferProposal2);
			}

			// Token: 0x06000751 RID: 1873 RVA: 0x0001E794 File Offset: 0x0001C994
			public unsafe void Execute(ComponentSystemBase componentSystem, EntityQuery query)
			{
				AcceptRefillMergeIntoHolder.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteWithStructuralChanges(componentSystem, query);
				this._runtimes = &runtimes;
				runtimes._entityProvider.IterateEntities((void*)(&this), (void*)this._runtimes, AcceptRefillMergeIntoHolder.<>c__DisplayClass_OnUpdate_LambdaJob0._performLambdaDelegate);
			}

			// Token: 0x06000752 RID: 1874 RVA: 0x0001E7DD File Offset: 0x0001C9DD
			public void ScheduleTimeInitialize(AcceptRefillMergeIntoHolder componentSystem)
			{
				this.hostInstance = componentSystem;
			}

			// Token: 0x04000655 RID: 1621
			public AcceptRefillMergeIntoHolder hostInstance;

			// Token: 0x04000656 RID: 1622
			private AcceptRefillMergeIntoHolder.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000657 RID: 1623
			[NativeDisableUnsafePtrRestriction]
			private unsafe AcceptRefillMergeIntoHolder.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000658 RID: 1624
			public static StructuralChangeEntityProvider.PerformLambdaDelegate _performLambdaDelegate = new StructuralChangeEntityProvider.PerformLambdaDelegate(AcceptRefillMergeIntoHolder.<>c__DisplayClass_OnUpdate_LambdaJob0.PerformLambda);

			// Token: 0x02000260 RID: 608
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000753 RID: 1875 RVA: 0x0001E7E6 File Offset: 0x0001C9E6
				public void ScheduleTimeInitialize(AcceptRefillMergeIntoHolder componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_proposal.ScheduleTimeInitialize(componentSystem, false);
				}

				// Token: 0x06000754 RID: 1876 RVA: 0x0001E804 File Offset: 0x0001CA04
				public AcceptRefillMergeIntoHolder.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteWithStructuralChanges(ComponentSystemBase p0, EntityQuery p1)
				{
					AcceptRefillMergeIntoHolder.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = default(AcceptRefillMergeIntoHolder.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes);
					runtimes._entityProvider.PrepareToExecuteWithStructuralChanges(p0, p1);
					runtimes.runtime_e = this.forParameter_e.PrepareToExecuteWithStructuralChanges(p0, p1);
					runtimes.runtime_proposal = this.forParameter_proposal.PrepareToExecuteWithStructuralChanges(p0, p1);
					return runtimes;
				}

				// Token: 0x04000659 RID: 1625
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x0400065A RID: 1626
				private LambdaParameterValueProvider_IComponentData<CItemTransferProposal> forParameter_proposal;

				// Token: 0x02000261 RID: 609
				public struct Runtimes
				{
					// Token: 0x0400065B RID: 1627
					public StructuralChangeEntityProvider _entityProvider;

					// Token: 0x0400065C RID: 1628
					public LambdaParameterValueProvider_Entity.StructuralChangeRuntime runtime_e;

					// Token: 0x0400065D RID: 1629
					public LambdaParameterValueProvider_IComponentData<CItemTransferProposal>.StructuralChangeRuntime runtime_proposal;
				}
			}
		}
	}
}
