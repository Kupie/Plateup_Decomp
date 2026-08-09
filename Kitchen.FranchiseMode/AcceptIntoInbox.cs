using System;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x0200002B RID: 43
	public class AcceptIntoInbox : TransferAcceptSystem
	{
		// Token: 0x06000085 RID: 133 RVA: 0x00004509 File Offset: 0x00002709
		protected override void Initialise()
		{
			base.Initialise();
			base.RequireSingletonForUpdate<SFranchiseMarker>();
		}

		// Token: 0x06000086 RID: 134 RVA: 0x00004518 File Offset: 0x00002718
		protected override void OnUpdate()
		{
			ForEachLambdaJobDescription entities = base.Entities;
			AcceptIntoInbox.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(AcceptIntoInbox.<>c__DisplayClass_OnUpdate_LambdaJob0);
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

		// Token: 0x06000087 RID: 135 RVA: 0x00004590 File Offset: 0x00002790
		public override void AcceptTransfer(Entity proposal_entity, Entity acceptance, EntityContext ctx, out Entity return_item)
		{
			return_item = default(Entity);
			CItemTransferProposal citemTransferProposal;
			if (!base.Require<CItemTransferProposal>(proposal_entity, out citemTransferProposal))
			{
				return;
			}
			ctx.Remove<CPersistentItemSlot>(citemTransferProposal.Item);
			PackSavePlants.V1 v = default(PackSavePlants.V1);
			if (v.Save(base.EntityManager, citemTransferProposal.Item))
			{
				ctx.Destroy(citemTransferProposal.Item);
				v.Load(base.EntityManager);
			}
			else
			{
				PackSaveUpgrades.V1 v2 = default(PackSaveUpgrades.V1);
				if (v2.Save(base.EntityManager, citemTransferProposal.Item))
				{
					ctx.Destroy(citemTransferProposal.Item);
					v2.Load(base.EntityManager);
				}
			}
			base.Set<CRequestSave>(base.EntityManager.CreateEntity(new ComponentType[] { typeof(CRequestSave) }), new CRequestSave
			{
				SaveType = SaveType.Auto
			});
		}

		// Token: 0x0600008A RID: 138 RVA: 0x0000474A File Offset: 0x0000294A
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = AcceptIntoInbox.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x0600008B RID: 139 RVA: 0x00004770 File Offset: 0x00002970
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadWrite<CItemTransferProposal>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x04000067 RID: 103
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000068 RID: 104
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x0200002C RID: 44
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0
		{
			// Token: 0x0600008C RID: 140 RVA: 0x000047D3 File Offset: 0x000029D3
			public void OriginalLambdaBody(Entity e, ref CItemTransferProposal proposal)
			{
				this.hostInstance.<OnUpdate>b__1_0(e, ref proposal);
			}

			// Token: 0x0600008E RID: 142 RVA: 0x000047FC File Offset: 0x000029FC
			public unsafe static void PerformLambda(void* jobStructPtr, void* runtimesPtr, Entity entity)
			{
				ref AcceptIntoInbox.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes ptr = ref UnsafeUtility.AsRef<AcceptIntoInbox.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes>(runtimesPtr);
				Entity entity2 = ptr.runtime_e.For(entity);
				CItemTransferProposal citemTransferProposal2;
				CItemTransferProposal citemTransferProposal = ptr.runtime_proposal.For(entity, out citemTransferProposal2);
				UnsafeUtility.AsRef<AcceptIntoInbox.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobStructPtr).OriginalLambdaBody(entity2, ref citemTransferProposal);
				ptr.runtime_proposal.WriteBack(entity, ref citemTransferProposal, ref citemTransferProposal2);
			}

			// Token: 0x0600008F RID: 143 RVA: 0x00004870 File Offset: 0x00002A70
			public unsafe void Execute(ComponentSystemBase componentSystem, EntityQuery query)
			{
				AcceptIntoInbox.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteWithStructuralChanges(componentSystem, query);
				this._runtimes = &runtimes;
				runtimes._entityProvider.IterateEntities((void*)(&this), (void*)this._runtimes, AcceptIntoInbox.<>c__DisplayClass_OnUpdate_LambdaJob0._performLambdaDelegate);
			}

			// Token: 0x06000090 RID: 144 RVA: 0x000048B9 File Offset: 0x00002AB9
			public void ScheduleTimeInitialize(AcceptIntoInbox componentSystem)
			{
				this.hostInstance = componentSystem;
			}

			// Token: 0x04000069 RID: 105
			public AcceptIntoInbox hostInstance;

			// Token: 0x0400006A RID: 106
			private AcceptIntoInbox.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x0400006B RID: 107
			[NativeDisableUnsafePtrRestriction]
			private unsafe AcceptIntoInbox.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x0400006C RID: 108
			public static StructuralChangeEntityProvider.PerformLambdaDelegate _performLambdaDelegate = new StructuralChangeEntityProvider.PerformLambdaDelegate(AcceptIntoInbox.<>c__DisplayClass_OnUpdate_LambdaJob0.PerformLambda);

			// Token: 0x0200002D RID: 45
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000091 RID: 145 RVA: 0x000048C2 File Offset: 0x00002AC2
				public void ScheduleTimeInitialize(AcceptIntoInbox componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_proposal.ScheduleTimeInitialize(componentSystem, false);
				}

				// Token: 0x06000092 RID: 146 RVA: 0x000048E0 File Offset: 0x00002AE0
				public AcceptIntoInbox.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteWithStructuralChanges(ComponentSystemBase p0, EntityQuery p1)
				{
					AcceptIntoInbox.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = default(AcceptIntoInbox.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes);
					runtimes._entityProvider.PrepareToExecuteWithStructuralChanges(p0, p1);
					runtimes.runtime_e = this.forParameter_e.PrepareToExecuteWithStructuralChanges(p0, p1);
					runtimes.runtime_proposal = this.forParameter_proposal.PrepareToExecuteWithStructuralChanges(p0, p1);
					return runtimes;
				}

				// Token: 0x0400006D RID: 109
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x0400006E RID: 110
				private LambdaParameterValueProvider_IComponentData<CItemTransferProposal> forParameter_proposal;

				// Token: 0x0200002E RID: 46
				public struct Runtimes
				{
					// Token: 0x0400006F RID: 111
					public StructuralChangeEntityProvider _entityProvider;

					// Token: 0x04000070 RID: 112
					public LambdaParameterValueProvider_Entity.StructuralChangeRuntime runtime_e;

					// Token: 0x04000071 RID: 113
					public LambdaParameterValueProvider_IComponentData<CItemTransferProposal>.StructuralChangeRuntime runtime_proposal;
				}
			}
		}
	}
}
