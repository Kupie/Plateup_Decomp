using System;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x02000255 RID: 597
	public class AcceptIntoIntoToolUser : TransferAcceptSystem
	{
		// Token: 0x0600072B RID: 1835 RVA: 0x0001D9D8 File Offset: 0x0001BBD8
		protected override void OnUpdate()
		{
			ForEachLambdaJobDescription entities = base.Entities;
			AcceptIntoIntoToolUser.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(AcceptIntoIntoToolUser.<>c__DisplayClass_OnUpdate_LambdaJob0);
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

		// Token: 0x0600072C RID: 1836 RVA: 0x0001DA50 File Offset: 0x0001BC50
		public override void AcceptTransfer(Entity proposal_entity, Entity acceptance, EntityContext ctx, out Entity return_item)
		{
			return_item = default(Entity);
			CItemTransferProposal citemTransferProposal;
			if (!base.Require<CItemTransferProposal>(proposal_entity, out citemTransferProposal))
			{
				return;
			}
			ctx.Set<CToolUser>(citemTransferProposal.Destination, new CToolUser
			{
				CurrentTool = citemTransferProposal.Item
			});
			ctx.Set<CToolInUse>(citemTransferProposal.Item, new CToolInUse
			{
				User = citemTransferProposal.Destination
			});
			ctx.Set<CHeldBy>(citemTransferProposal.Item, default(CHeldBy));
		}

		// Token: 0x0600072F RID: 1839 RVA: 0x0001DB67 File Offset: 0x0001BD67
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = AcceptIntoIntoToolUser.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000730 RID: 1840 RVA: 0x0001DB8C File Offset: 0x0001BD8C
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadWrite<CItemTransferProposal>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x0400063A RID: 1594
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x0400063B RID: 1595
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x02000256 RID: 598
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0
		{
			// Token: 0x06000731 RID: 1841 RVA: 0x0001DBEF File Offset: 0x0001BDEF
			public void OriginalLambdaBody(Entity e, ref CItemTransferProposal proposal)
			{
				this.hostInstance.<OnUpdate>b__0_0(e, ref proposal);
			}

			// Token: 0x06000733 RID: 1843 RVA: 0x0001DC18 File Offset: 0x0001BE18
			public unsafe static void PerformLambda(void* jobStructPtr, void* runtimesPtr, Entity entity)
			{
				ref AcceptIntoIntoToolUser.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes ptr = ref UnsafeUtility.AsRef<AcceptIntoIntoToolUser.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes>(runtimesPtr);
				Entity entity2 = ptr.runtime_e.For(entity);
				CItemTransferProposal citemTransferProposal2;
				CItemTransferProposal citemTransferProposal = ptr.runtime_proposal.For(entity, out citemTransferProposal2);
				UnsafeUtility.AsRef<AcceptIntoIntoToolUser.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobStructPtr).OriginalLambdaBody(entity2, ref citemTransferProposal);
				ptr.runtime_proposal.WriteBack(entity, ref citemTransferProposal, ref citemTransferProposal2);
			}

			// Token: 0x06000734 RID: 1844 RVA: 0x0001DC8C File Offset: 0x0001BE8C
			public unsafe void Execute(ComponentSystemBase componentSystem, EntityQuery query)
			{
				AcceptIntoIntoToolUser.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteWithStructuralChanges(componentSystem, query);
				this._runtimes = &runtimes;
				runtimes._entityProvider.IterateEntities((void*)(&this), (void*)this._runtimes, AcceptIntoIntoToolUser.<>c__DisplayClass_OnUpdate_LambdaJob0._performLambdaDelegate);
			}

			// Token: 0x06000735 RID: 1845 RVA: 0x0001DCD5 File Offset: 0x0001BED5
			public void ScheduleTimeInitialize(AcceptIntoIntoToolUser componentSystem)
			{
				this.hostInstance = componentSystem;
			}

			// Token: 0x0400063C RID: 1596
			public AcceptIntoIntoToolUser hostInstance;

			// Token: 0x0400063D RID: 1597
			private AcceptIntoIntoToolUser.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x0400063E RID: 1598
			[NativeDisableUnsafePtrRestriction]
			private unsafe AcceptIntoIntoToolUser.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x0400063F RID: 1599
			public static StructuralChangeEntityProvider.PerformLambdaDelegate _performLambdaDelegate = new StructuralChangeEntityProvider.PerformLambdaDelegate(AcceptIntoIntoToolUser.<>c__DisplayClass_OnUpdate_LambdaJob0.PerformLambda);

			// Token: 0x02000257 RID: 599
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000736 RID: 1846 RVA: 0x0001DCDE File Offset: 0x0001BEDE
				public void ScheduleTimeInitialize(AcceptIntoIntoToolUser componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_proposal.ScheduleTimeInitialize(componentSystem, false);
				}

				// Token: 0x06000737 RID: 1847 RVA: 0x0001DCFC File Offset: 0x0001BEFC
				public AcceptIntoIntoToolUser.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteWithStructuralChanges(ComponentSystemBase p0, EntityQuery p1)
				{
					AcceptIntoIntoToolUser.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = default(AcceptIntoIntoToolUser.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes);
					runtimes._entityProvider.PrepareToExecuteWithStructuralChanges(p0, p1);
					runtimes.runtime_e = this.forParameter_e.PrepareToExecuteWithStructuralChanges(p0, p1);
					runtimes.runtime_proposal = this.forParameter_proposal.PrepareToExecuteWithStructuralChanges(p0, p1);
					return runtimes;
				}

				// Token: 0x04000640 RID: 1600
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000641 RID: 1601
				private LambdaParameterValueProvider_IComponentData<CItemTransferProposal> forParameter_proposal;

				// Token: 0x02000258 RID: 600
				public struct Runtimes
				{
					// Token: 0x04000642 RID: 1602
					public StructuralChangeEntityProvider _entityProvider;

					// Token: 0x04000643 RID: 1603
					public LambdaParameterValueProvider_Entity.StructuralChangeRuntime runtime_e;

					// Token: 0x04000644 RID: 1604
					public LambdaParameterValueProvider_IComponentData<CItemTransferProposal>.StructuralChangeRuntime runtime_proposal;
				}
			}
		}
	}
}
