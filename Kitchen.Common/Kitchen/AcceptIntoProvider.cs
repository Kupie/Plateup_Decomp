using System;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x02000245 RID: 581
	public class AcceptIntoProvider : TransferAcceptSystem
	{
		// Token: 0x060006F6 RID: 1782 RVA: 0x0001CA68 File Offset: 0x0001AC68
		protected override void OnUpdate()
		{
			ForEachLambdaJobDescription entities = base.Entities;
			AcceptIntoProvider.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(AcceptIntoProvider.<>c__DisplayClass_OnUpdate_LambdaJob0);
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

		// Token: 0x060006F7 RID: 1783 RVA: 0x0001CAE0 File Offset: 0x0001ACE0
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
			if (citemProvider.Maximum > 0)
			{
				if (base.Has<CProviderFillsOnAccept>(citemTransferProposal.Destination))
				{
					citemProvider.Available = citemProvider.Maximum;
				}
				else
				{
					citemProvider.Available++;
				}
				citemProvider.ProvidedItem = citemTransferProposal.ItemData.ID;
				citemProvider.ProvidedComponents = citemTransferProposal.ItemData.Items;
				base.SetComponent<CItemProvider>(citemTransferProposal.Destination, citemProvider);
			}
			ctx.Destroy(citemTransferProposal.Item);
		}

		// Token: 0x060006FA RID: 1786 RVA: 0x0001CC70 File Offset: 0x0001AE70
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = AcceptIntoProvider.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x060006FB RID: 1787 RVA: 0x0001CC94 File Offset: 0x0001AE94
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadWrite<CItemTransferProposal>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x0400060E RID: 1550
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x0400060F RID: 1551
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x02000246 RID: 582
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0
		{
			// Token: 0x060006FC RID: 1788 RVA: 0x0001CCF7 File Offset: 0x0001AEF7
			public void OriginalLambdaBody(Entity e, ref CItemTransferProposal proposal)
			{
				this.hostInstance.<OnUpdate>b__0_0(e, ref proposal);
			}

			// Token: 0x060006FE RID: 1790 RVA: 0x0001CD20 File Offset: 0x0001AF20
			public unsafe static void PerformLambda(void* jobStructPtr, void* runtimesPtr, Entity entity)
			{
				ref AcceptIntoProvider.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes ptr = ref UnsafeUtility.AsRef<AcceptIntoProvider.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes>(runtimesPtr);
				Entity entity2 = ptr.runtime_e.For(entity);
				CItemTransferProposal citemTransferProposal2;
				CItemTransferProposal citemTransferProposal = ptr.runtime_proposal.For(entity, out citemTransferProposal2);
				UnsafeUtility.AsRef<AcceptIntoProvider.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobStructPtr).OriginalLambdaBody(entity2, ref citemTransferProposal);
				ptr.runtime_proposal.WriteBack(entity, ref citemTransferProposal, ref citemTransferProposal2);
			}

			// Token: 0x060006FF RID: 1791 RVA: 0x0001CD94 File Offset: 0x0001AF94
			public unsafe void Execute(ComponentSystemBase componentSystem, EntityQuery query)
			{
				AcceptIntoProvider.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteWithStructuralChanges(componentSystem, query);
				this._runtimes = &runtimes;
				runtimes._entityProvider.IterateEntities((void*)(&this), (void*)this._runtimes, AcceptIntoProvider.<>c__DisplayClass_OnUpdate_LambdaJob0._performLambdaDelegate);
			}

			// Token: 0x06000700 RID: 1792 RVA: 0x0001CDDD File Offset: 0x0001AFDD
			public void ScheduleTimeInitialize(AcceptIntoProvider componentSystem)
			{
				this.hostInstance = componentSystem;
			}

			// Token: 0x04000610 RID: 1552
			public AcceptIntoProvider hostInstance;

			// Token: 0x04000611 RID: 1553
			private AcceptIntoProvider.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000612 RID: 1554
			[NativeDisableUnsafePtrRestriction]
			private unsafe AcceptIntoProvider.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000613 RID: 1555
			public static StructuralChangeEntityProvider.PerformLambdaDelegate _performLambdaDelegate = new StructuralChangeEntityProvider.PerformLambdaDelegate(AcceptIntoProvider.<>c__DisplayClass_OnUpdate_LambdaJob0.PerformLambda);

			// Token: 0x02000247 RID: 583
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000701 RID: 1793 RVA: 0x0001CDE6 File Offset: 0x0001AFE6
				public void ScheduleTimeInitialize(AcceptIntoProvider componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_proposal.ScheduleTimeInitialize(componentSystem, false);
				}

				// Token: 0x06000702 RID: 1794 RVA: 0x0001CE04 File Offset: 0x0001B004
				public AcceptIntoProvider.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteWithStructuralChanges(ComponentSystemBase p0, EntityQuery p1)
				{
					AcceptIntoProvider.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = default(AcceptIntoProvider.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes);
					runtimes._entityProvider.PrepareToExecuteWithStructuralChanges(p0, p1);
					runtimes.runtime_e = this.forParameter_e.PrepareToExecuteWithStructuralChanges(p0, p1);
					runtimes.runtime_proposal = this.forParameter_proposal.PrepareToExecuteWithStructuralChanges(p0, p1);
					return runtimes;
				}

				// Token: 0x04000614 RID: 1556
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000615 RID: 1557
				private LambdaParameterValueProvider_IComponentData<CItemTransferProposal> forParameter_proposal;

				// Token: 0x02000248 RID: 584
				public struct Runtimes
				{
					// Token: 0x04000616 RID: 1558
					public StructuralChangeEntityProvider _entityProvider;

					// Token: 0x04000617 RID: 1559
					public LambdaParameterValueProvider_Entity.StructuralChangeRuntime runtime_e;

					// Token: 0x04000618 RID: 1560
					public LambdaParameterValueProvider_IComponentData<CItemTransferProposal>.StructuralChangeRuntime runtime_proposal;
				}
			}
		}
	}
}
