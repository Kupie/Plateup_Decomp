using System;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x02000249 RID: 585
	public class AcceptIntoProviderRefresh : TransferAcceptSystem
	{
		// Token: 0x06000703 RID: 1795 RVA: 0x0001CE5C File Offset: 0x0001B05C
		protected override void OnUpdate()
		{
			ForEachLambdaJobDescription entities = base.Entities;
			AcceptIntoProviderRefresh.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(AcceptIntoProviderRefresh.<>c__DisplayClass_OnUpdate_LambdaJob0);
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

		// Token: 0x06000704 RID: 1796 RVA: 0x0001CED4 File Offset: 0x0001B0D4
		public override void AcceptTransfer(Entity proposal_entity, Entity acceptance, EntityContext ctx, out Entity return_item)
		{
			return_item = default(Entity);
			CItemTransferProposal citemTransferProposal;
			if (!base.Require<CItemTransferProposal>(proposal_entity, out citemTransferProposal))
			{
				return;
			}
			CItemProvider citemProvider;
			if (!base.Require<CItemProvider>(citemTransferProposal.Destination, out citemProvider))
			{
				return;
			}
			citemProvider.Available = citemProvider.Maximum;
			base.SetComponent<CItemProvider>(citemTransferProposal.Destination, citemProvider);
			ctx.Destroy(citemTransferProposal.Item);
		}

		// Token: 0x06000707 RID: 1799 RVA: 0x0001CFCE File Offset: 0x0001B1CE
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = AcceptIntoProviderRefresh.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000708 RID: 1800 RVA: 0x0001CFF4 File Offset: 0x0001B1F4
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadWrite<CItemTransferProposal>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x04000619 RID: 1561
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x0400061A RID: 1562
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x0200024A RID: 586
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0
		{
			// Token: 0x06000709 RID: 1801 RVA: 0x0001D057 File Offset: 0x0001B257
			public void OriginalLambdaBody(Entity e, ref CItemTransferProposal proposal)
			{
				this.hostInstance.<OnUpdate>b__0_0(e, ref proposal);
			}

			// Token: 0x0600070B RID: 1803 RVA: 0x0001D080 File Offset: 0x0001B280
			public unsafe static void PerformLambda(void* jobStructPtr, void* runtimesPtr, Entity entity)
			{
				ref AcceptIntoProviderRefresh.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes ptr = ref UnsafeUtility.AsRef<AcceptIntoProviderRefresh.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes>(runtimesPtr);
				Entity entity2 = ptr.runtime_e.For(entity);
				CItemTransferProposal citemTransferProposal2;
				CItemTransferProposal citemTransferProposal = ptr.runtime_proposal.For(entity, out citemTransferProposal2);
				UnsafeUtility.AsRef<AcceptIntoProviderRefresh.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobStructPtr).OriginalLambdaBody(entity2, ref citemTransferProposal);
				ptr.runtime_proposal.WriteBack(entity, ref citemTransferProposal, ref citemTransferProposal2);
			}

			// Token: 0x0600070C RID: 1804 RVA: 0x0001D0F4 File Offset: 0x0001B2F4
			public unsafe void Execute(ComponentSystemBase componentSystem, EntityQuery query)
			{
				AcceptIntoProviderRefresh.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteWithStructuralChanges(componentSystem, query);
				this._runtimes = &runtimes;
				runtimes._entityProvider.IterateEntities((void*)(&this), (void*)this._runtimes, AcceptIntoProviderRefresh.<>c__DisplayClass_OnUpdate_LambdaJob0._performLambdaDelegate);
			}

			// Token: 0x0600070D RID: 1805 RVA: 0x0001D13D File Offset: 0x0001B33D
			public void ScheduleTimeInitialize(AcceptIntoProviderRefresh componentSystem)
			{
				this.hostInstance = componentSystem;
			}

			// Token: 0x0400061B RID: 1563
			public AcceptIntoProviderRefresh hostInstance;

			// Token: 0x0400061C RID: 1564
			private AcceptIntoProviderRefresh.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x0400061D RID: 1565
			[NativeDisableUnsafePtrRestriction]
			private unsafe AcceptIntoProviderRefresh.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x0400061E RID: 1566
			public static StructuralChangeEntityProvider.PerformLambdaDelegate _performLambdaDelegate = new StructuralChangeEntityProvider.PerformLambdaDelegate(AcceptIntoProviderRefresh.<>c__DisplayClass_OnUpdate_LambdaJob0.PerformLambda);

			// Token: 0x0200024B RID: 587
			private struct LambdaParameterValueProviders
			{
				// Token: 0x0600070E RID: 1806 RVA: 0x0001D146 File Offset: 0x0001B346
				public void ScheduleTimeInitialize(AcceptIntoProviderRefresh componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_proposal.ScheduleTimeInitialize(componentSystem, false);
				}

				// Token: 0x0600070F RID: 1807 RVA: 0x0001D164 File Offset: 0x0001B364
				public AcceptIntoProviderRefresh.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteWithStructuralChanges(ComponentSystemBase p0, EntityQuery p1)
				{
					AcceptIntoProviderRefresh.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = default(AcceptIntoProviderRefresh.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes);
					runtimes._entityProvider.PrepareToExecuteWithStructuralChanges(p0, p1);
					runtimes.runtime_e = this.forParameter_e.PrepareToExecuteWithStructuralChanges(p0, p1);
					runtimes.runtime_proposal = this.forParameter_proposal.PrepareToExecuteWithStructuralChanges(p0, p1);
					return runtimes;
				}

				// Token: 0x0400061F RID: 1567
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000620 RID: 1568
				private LambdaParameterValueProvider_IComponentData<CItemTransferProposal> forParameter_proposal;

				// Token: 0x0200024C RID: 588
				public struct Runtimes
				{
					// Token: 0x04000621 RID: 1569
					public StructuralChangeEntityProvider _entityProvider;

					// Token: 0x04000622 RID: 1570
					public LambdaParameterValueProvider_Entity.StructuralChangeRuntime runtime_e;

					// Token: 0x04000623 RID: 1571
					public LambdaParameterValueProvider_IComponentData<CItemTransferProposal>.StructuralChangeRuntime runtime_proposal;
				}
			}
		}
	}
}
