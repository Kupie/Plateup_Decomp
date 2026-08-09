using System;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x02000241 RID: 577
	public class AcceptIntoHolder : TransferAcceptSystem
	{
		// Token: 0x060006E9 RID: 1769 RVA: 0x0001C6A8 File Offset: 0x0001A8A8
		protected override void OnUpdate()
		{
			ForEachLambdaJobDescription entities = base.Entities;
			AcceptIntoHolder.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(AcceptIntoHolder.<>c__DisplayClass_OnUpdate_LambdaJob0);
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

		// Token: 0x060006EA RID: 1770 RVA: 0x0001C720 File Offset: 0x0001A920
		public override void AcceptTransfer(Entity proposal_entity, Entity acceptance, EntityContext ctx, out Entity return_item)
		{
			return_item = default(Entity);
			CItemTransferProposal citemTransferProposal;
			if (!base.Require<CItemTransferProposal>(proposal_entity, out citemTransferProposal))
			{
				return;
			}
			ctx.Set<CHeldBy>(citemTransferProposal.Item, new CHeldBy
			{
				Holder = citemTransferProposal.Destination
			});
			ctx.Set<CItemHolder>(citemTransferProposal.Destination, new CItemHolder
			{
				HeldItem = citemTransferProposal.Item
			});
		}

		// Token: 0x060006ED RID: 1773 RVA: 0x0001C87A File Offset: 0x0001AA7A
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = AcceptIntoHolder.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x060006EE RID: 1774 RVA: 0x0001C8A0 File Offset: 0x0001AAA0
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadWrite<CItemTransferProposal>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x04000603 RID: 1539
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000604 RID: 1540
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x02000242 RID: 578
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0
		{
			// Token: 0x060006EF RID: 1775 RVA: 0x0001C903 File Offset: 0x0001AB03
			public void OriginalLambdaBody(Entity e, ref CItemTransferProposal proposal)
			{
				this.hostInstance.<OnUpdate>b__0_0(e, ref proposal);
			}

			// Token: 0x060006F1 RID: 1777 RVA: 0x0001C92C File Offset: 0x0001AB2C
			public unsafe static void PerformLambda(void* jobStructPtr, void* runtimesPtr, Entity entity)
			{
				ref AcceptIntoHolder.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes ptr = ref UnsafeUtility.AsRef<AcceptIntoHolder.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes>(runtimesPtr);
				Entity entity2 = ptr.runtime_e.For(entity);
				CItemTransferProposal citemTransferProposal2;
				CItemTransferProposal citemTransferProposal = ptr.runtime_proposal.For(entity, out citemTransferProposal2);
				UnsafeUtility.AsRef<AcceptIntoHolder.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobStructPtr).OriginalLambdaBody(entity2, ref citemTransferProposal);
				ptr.runtime_proposal.WriteBack(entity, ref citemTransferProposal, ref citemTransferProposal2);
			}

			// Token: 0x060006F2 RID: 1778 RVA: 0x0001C9A0 File Offset: 0x0001ABA0
			public unsafe void Execute(ComponentSystemBase componentSystem, EntityQuery query)
			{
				AcceptIntoHolder.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteWithStructuralChanges(componentSystem, query);
				this._runtimes = &runtimes;
				runtimes._entityProvider.IterateEntities((void*)(&this), (void*)this._runtimes, AcceptIntoHolder.<>c__DisplayClass_OnUpdate_LambdaJob0._performLambdaDelegate);
			}

			// Token: 0x060006F3 RID: 1779 RVA: 0x0001C9E9 File Offset: 0x0001ABE9
			public void ScheduleTimeInitialize(AcceptIntoHolder componentSystem)
			{
				this.hostInstance = componentSystem;
			}

			// Token: 0x04000605 RID: 1541
			public AcceptIntoHolder hostInstance;

			// Token: 0x04000606 RID: 1542
			private AcceptIntoHolder.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000607 RID: 1543
			[NativeDisableUnsafePtrRestriction]
			private unsafe AcceptIntoHolder.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000608 RID: 1544
			public static StructuralChangeEntityProvider.PerformLambdaDelegate _performLambdaDelegate = new StructuralChangeEntityProvider.PerformLambdaDelegate(AcceptIntoHolder.<>c__DisplayClass_OnUpdate_LambdaJob0.PerformLambda);

			// Token: 0x02000243 RID: 579
			private struct LambdaParameterValueProviders
			{
				// Token: 0x060006F4 RID: 1780 RVA: 0x0001C9F2 File Offset: 0x0001ABF2
				public void ScheduleTimeInitialize(AcceptIntoHolder componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_proposal.ScheduleTimeInitialize(componentSystem, false);
				}

				// Token: 0x060006F5 RID: 1781 RVA: 0x0001CA10 File Offset: 0x0001AC10
				public AcceptIntoHolder.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteWithStructuralChanges(ComponentSystemBase p0, EntityQuery p1)
				{
					AcceptIntoHolder.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = default(AcceptIntoHolder.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes);
					runtimes._entityProvider.PrepareToExecuteWithStructuralChanges(p0, p1);
					runtimes.runtime_e = this.forParameter_e.PrepareToExecuteWithStructuralChanges(p0, p1);
					runtimes.runtime_proposal = this.forParameter_proposal.PrepareToExecuteWithStructuralChanges(p0, p1);
					return runtimes;
				}

				// Token: 0x04000609 RID: 1545
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x0400060A RID: 1546
				private LambdaParameterValueProvider_IComponentData<CItemTransferProposal> forParameter_proposal;

				// Token: 0x02000244 RID: 580
				public struct Runtimes
				{
					// Token: 0x0400060B RID: 1547
					public StructuralChangeEntityProvider _entityProvider;

					// Token: 0x0400060C RID: 1548
					public LambdaParameterValueProvider_Entity.StructuralChangeRuntime runtime_e;

					// Token: 0x0400060D RID: 1549
					public LambdaParameterValueProvider_IComponentData<CItemTransferProposal>.StructuralChangeRuntime runtime_proposal;
				}
			}
		}
	}
}
