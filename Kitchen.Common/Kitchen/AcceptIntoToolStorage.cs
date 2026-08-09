using System;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x02000251 RID: 593
	public class AcceptIntoToolStorage : TransferAcceptSystem
	{
		// Token: 0x0600071D RID: 1821 RVA: 0x0001D51C File Offset: 0x0001B71C
		protected override void OnUpdate()
		{
			ForEachLambdaJobDescription entities = base.Entities;
			AcceptIntoToolStorage.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(AcceptIntoToolStorage.<>c__DisplayClass_OnUpdate_LambdaJob0);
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

		// Token: 0x0600071E RID: 1822 RVA: 0x0001D594 File Offset: 0x0001B794
		public override void AcceptTransfer(Entity proposal_entity, Entity acceptance, EntityContext ctx, out Entity return_item)
		{
			return_item = default(Entity);
			CItemTransferProposal citemTransferProposal;
			if (!base.Require<CItemTransferProposal>(proposal_entity, out citemTransferProposal))
			{
				return;
			}
			Entity entity = this.DetermineStorageTool(citemTransferProposal.Destination);
			DynamicBuffer<CItemStored> dynamicBuffer;
			if (!base.RequireBuffer<CItemStored>(entity, out dynamicBuffer))
			{
				return;
			}
			dynamicBuffer.Add(citemTransferProposal.Item);
			ctx.Set<CToolInteractionMemory>(entity, new CToolInteractionMemory
			{
				LastEntity = citemTransferProposal.Source,
				LastWasDrop = false
			});
			ctx.Set<CStoredBy>(citemTransferProposal.Item, new CStoredBy
			{
				Storage = entity
			});
		}

		// Token: 0x0600071F RID: 1823 RVA: 0x0001D628 File Offset: 0x0001B828
		private Entity DetermineStorageTool(Entity entity)
		{
			CToolUser ctoolUser;
			if (base.Require<CToolUser>(entity, out ctoolUser))
			{
				return ctoolUser.CurrentTool;
			}
			CItemHolder citemHolder;
			if (base.Require<CItemHolder>(entity, out citemHolder))
			{
				return citemHolder.HeldItem;
			}
			return default(Entity);
		}

		// Token: 0x06000722 RID: 1826 RVA: 0x0001D7EC File Offset: 0x0001B9EC
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = AcceptIntoToolStorage.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000723 RID: 1827 RVA: 0x0001D810 File Offset: 0x0001BA10
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadWrite<CItemTransferProposal>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x0400062F RID: 1583
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000630 RID: 1584
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x02000252 RID: 594
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0
		{
			// Token: 0x06000724 RID: 1828 RVA: 0x0001D873 File Offset: 0x0001BA73
			public void OriginalLambdaBody(Entity e, ref CItemTransferProposal proposal)
			{
				this.hostInstance.<OnUpdate>b__0_0(e, ref proposal);
			}

			// Token: 0x06000726 RID: 1830 RVA: 0x0001D89C File Offset: 0x0001BA9C
			public unsafe static void PerformLambda(void* jobStructPtr, void* runtimesPtr, Entity entity)
			{
				ref AcceptIntoToolStorage.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes ptr = ref UnsafeUtility.AsRef<AcceptIntoToolStorage.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes>(runtimesPtr);
				Entity entity2 = ptr.runtime_e.For(entity);
				CItemTransferProposal citemTransferProposal2;
				CItemTransferProposal citemTransferProposal = ptr.runtime_proposal.For(entity, out citemTransferProposal2);
				UnsafeUtility.AsRef<AcceptIntoToolStorage.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobStructPtr).OriginalLambdaBody(entity2, ref citemTransferProposal);
				ptr.runtime_proposal.WriteBack(entity, ref citemTransferProposal, ref citemTransferProposal2);
			}

			// Token: 0x06000727 RID: 1831 RVA: 0x0001D910 File Offset: 0x0001BB10
			public unsafe void Execute(ComponentSystemBase componentSystem, EntityQuery query)
			{
				AcceptIntoToolStorage.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteWithStructuralChanges(componentSystem, query);
				this._runtimes = &runtimes;
				runtimes._entityProvider.IterateEntities((void*)(&this), (void*)this._runtimes, AcceptIntoToolStorage.<>c__DisplayClass_OnUpdate_LambdaJob0._performLambdaDelegate);
			}

			// Token: 0x06000728 RID: 1832 RVA: 0x0001D959 File Offset: 0x0001BB59
			public void ScheduleTimeInitialize(AcceptIntoToolStorage componentSystem)
			{
				this.hostInstance = componentSystem;
			}

			// Token: 0x04000631 RID: 1585
			public AcceptIntoToolStorage hostInstance;

			// Token: 0x04000632 RID: 1586
			private AcceptIntoToolStorage.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000633 RID: 1587
			[NativeDisableUnsafePtrRestriction]
			private unsafe AcceptIntoToolStorage.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000634 RID: 1588
			public static StructuralChangeEntityProvider.PerformLambdaDelegate _performLambdaDelegate = new StructuralChangeEntityProvider.PerformLambdaDelegate(AcceptIntoToolStorage.<>c__DisplayClass_OnUpdate_LambdaJob0.PerformLambda);

			// Token: 0x02000253 RID: 595
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000729 RID: 1833 RVA: 0x0001D962 File Offset: 0x0001BB62
				public void ScheduleTimeInitialize(AcceptIntoToolStorage componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_proposal.ScheduleTimeInitialize(componentSystem, false);
				}

				// Token: 0x0600072A RID: 1834 RVA: 0x0001D980 File Offset: 0x0001BB80
				public AcceptIntoToolStorage.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteWithStructuralChanges(ComponentSystemBase p0, EntityQuery p1)
				{
					AcceptIntoToolStorage.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = default(AcceptIntoToolStorage.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes);
					runtimes._entityProvider.PrepareToExecuteWithStructuralChanges(p0, p1);
					runtimes.runtime_e = this.forParameter_e.PrepareToExecuteWithStructuralChanges(p0, p1);
					runtimes.runtime_proposal = this.forParameter_proposal.PrepareToExecuteWithStructuralChanges(p0, p1);
					return runtimes;
				}

				// Token: 0x04000635 RID: 1589
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000636 RID: 1590
				private LambdaParameterValueProvider_IComponentData<CItemTransferProposal> forParameter_proposal;

				// Token: 0x02000254 RID: 596
				public struct Runtimes
				{
					// Token: 0x04000637 RID: 1591
					public StructuralChangeEntityProvider _entityProvider;

					// Token: 0x04000638 RID: 1592
					public LambdaParameterValueProvider_Entity.StructuralChangeRuntime runtime_e;

					// Token: 0x04000639 RID: 1593
					public LambdaParameterValueProvider_IComponentData<CItemTransferProposal>.StructuralChangeRuntime runtime_proposal;
				}
			}
		}
	}
}
