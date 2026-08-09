using System;
using System.Runtime.InteropServices;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x020000C8 RID: 200
	public class PutDishesBackIntoCabinet : TransferAcceptSystem
	{
		// Token: 0x06000222 RID: 546 RVA: 0x0000DCF8 File Offset: 0x0000BEF8
		protected override void OnUpdate()
		{
			ForEachLambdaJobDescription entities = base.Entities;
			PutDishesBackIntoCabinet.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(PutDishesBackIntoCabinet.<>c__DisplayClass_OnUpdate_LambdaJob0);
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

		// Token: 0x06000223 RID: 547 RVA: 0x0000DD70 File Offset: 0x0000BF70
		public override void AcceptTransfer(Entity proposal_entity, Entity acceptance, EntityContext ctx, out Entity return_item)
		{
			return_item = default(Entity);
			CItemTransferProposal citemTransferProposal;
			if (!base.Require<CItemTransferProposal>(proposal_entity, out citemTransferProposal))
			{
				return;
			}
			ctx.Destroy(citemTransferProposal.Item);
		}

		// Token: 0x06000226 RID: 550 RVA: 0x0000DE2B File Offset: 0x0000C02B
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = PutDishesBackIntoCabinet.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000227 RID: 551 RVA: 0x0000DE50 File Offset: 0x0000C050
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

		// Token: 0x040001FC RID: 508
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x040001FD RID: 509
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x020000C9 RID: 201
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0
		{
			// Token: 0x06000228 RID: 552 RVA: 0x0000DEC3 File Offset: 0x0000C0C3
			public void OriginalLambdaBody(Entity e, ref CItemTransferProposal proposal, [In] ref CInteractionTransferProposal interaction)
			{
				this.hostInstance.<OnUpdate>b__0_0(e, ref proposal, in interaction);
			}

			// Token: 0x0600022A RID: 554 RVA: 0x0000DEF0 File Offset: 0x0000C0F0
			public unsafe static void PerformLambda(void* jobStructPtr, void* runtimesPtr, Entity entity)
			{
				ref PutDishesBackIntoCabinet.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes ptr = ref UnsafeUtility.AsRef<PutDishesBackIntoCabinet.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes>(runtimesPtr);
				Entity entity2 = ptr.runtime_e.For(entity);
				CItemTransferProposal citemTransferProposal2;
				CItemTransferProposal citemTransferProposal = ptr.runtime_proposal.For(entity, out citemTransferProposal2);
				CInteractionTransferProposal cinteractionTransferProposal2;
				CInteractionTransferProposal cinteractionTransferProposal = ptr.runtime_interaction.For(entity, out cinteractionTransferProposal2);
				UnsafeUtility.AsRef<PutDishesBackIntoCabinet.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobStructPtr).OriginalLambdaBody(entity2, ref citemTransferProposal, ref cinteractionTransferProposal);
				ptr.runtime_proposal.WriteBack(entity, ref citemTransferProposal, ref citemTransferProposal2);
			}

			// Token: 0x0600022B RID: 555 RVA: 0x0000DF7C File Offset: 0x0000C17C
			public unsafe void Execute(ComponentSystemBase componentSystem, EntityQuery query)
			{
				PutDishesBackIntoCabinet.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteWithStructuralChanges(componentSystem, query);
				this._runtimes = &runtimes;
				runtimes._entityProvider.IterateEntities((void*)(&this), (void*)this._runtimes, PutDishesBackIntoCabinet.<>c__DisplayClass_OnUpdate_LambdaJob0._performLambdaDelegate);
			}

			// Token: 0x0600022C RID: 556 RVA: 0x0000DFC5 File Offset: 0x0000C1C5
			public void ScheduleTimeInitialize(PutDishesBackIntoCabinet componentSystem)
			{
				this.hostInstance = componentSystem;
			}

			// Token: 0x040001FE RID: 510
			public PutDishesBackIntoCabinet hostInstance;

			// Token: 0x040001FF RID: 511
			private PutDishesBackIntoCabinet.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000200 RID: 512
			[NativeDisableUnsafePtrRestriction]
			private unsafe PutDishesBackIntoCabinet.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000201 RID: 513
			public static StructuralChangeEntityProvider.PerformLambdaDelegate _performLambdaDelegate = new StructuralChangeEntityProvider.PerformLambdaDelegate(PutDishesBackIntoCabinet.<>c__DisplayClass_OnUpdate_LambdaJob0.PerformLambda);

			// Token: 0x020000CA RID: 202
			private struct LambdaParameterValueProviders
			{
				// Token: 0x0600022D RID: 557 RVA: 0x0000DFCE File Offset: 0x0000C1CE
				public void ScheduleTimeInitialize(PutDishesBackIntoCabinet componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_proposal.ScheduleTimeInitialize(componentSystem, false);
					this.forParameter_interaction.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x0600022E RID: 558 RVA: 0x0000DFF8 File Offset: 0x0000C1F8
				public PutDishesBackIntoCabinet.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteWithStructuralChanges(ComponentSystemBase p0, EntityQuery p1)
				{
					PutDishesBackIntoCabinet.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = default(PutDishesBackIntoCabinet.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes);
					runtimes._entityProvider.PrepareToExecuteWithStructuralChanges(p0, p1);
					runtimes.runtime_e = this.forParameter_e.PrepareToExecuteWithStructuralChanges(p0, p1);
					runtimes.runtime_proposal = this.forParameter_proposal.PrepareToExecuteWithStructuralChanges(p0, p1);
					runtimes.runtime_interaction = this.forParameter_interaction.PrepareToExecuteWithStructuralChanges(p0, p1);
					return runtimes;
				}

				// Token: 0x04000202 RID: 514
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000203 RID: 515
				private LambdaParameterValueProvider_IComponentData<CItemTransferProposal> forParameter_proposal;

				// Token: 0x04000204 RID: 516
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CInteractionTransferProposal> forParameter_interaction;

				// Token: 0x020000CB RID: 203
				public struct Runtimes
				{
					// Token: 0x04000205 RID: 517
					public StructuralChangeEntityProvider _entityProvider;

					// Token: 0x04000206 RID: 518
					public LambdaParameterValueProvider_Entity.StructuralChangeRuntime runtime_e;

					// Token: 0x04000207 RID: 519
					public LambdaParameterValueProvider_IComponentData<CItemTransferProposal>.StructuralChangeRuntime runtime_proposal;

					// Token: 0x04000208 RID: 520
					public LambdaParameterValueProvider_IComponentData<CInteractionTransferProposal>.StructuralChangeRuntime runtime_interaction;
				}
			}
		}
	}
}
