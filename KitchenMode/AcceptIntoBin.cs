using System;
using KitchenData;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x020006D1 RID: 1745
	public class AcceptIntoBin : TransferAcceptSystem
	{
		// Token: 0x06001399 RID: 5017 RVA: 0x000543B0 File Offset: 0x000525B0
		protected override void OnUpdate()
		{
			AcceptIntoBin.<>c__DisplayClass0_0 CS$<>8__locals1 = default(AcceptIntoBin.<>c__DisplayClass0_0);
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.sink_bins_blocked = base.GetOrCreate<SGlobalStatusList>().Has(RestaurantStatus.BlockSinkBins);
			ForEachLambdaJobDescription entities = base.Entities;
			AcceptIntoBin.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(AcceptIntoBin.<>c__DisplayClass_OnUpdate_LambdaJob0);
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

		// Token: 0x0600139A RID: 5018 RVA: 0x00054474 File Offset: 0x00052674
		public override void AcceptTransfer(Entity proposal_entity, Entity acceptance, EntityContext ctx, out Entity return_item)
		{
			return_item = default(Entity);
			CItemTransferProposal citemTransferProposal;
			if (!base.Require<CItemTransferProposal>(proposal_entity, out citemTransferProposal))
			{
				return;
			}
			Item item;
			if (!base.Data.TryGet<Item>(citemTransferProposal.ItemData.ID, out item, false))
			{
				return;
			}
			if (item.DisposesTo != null)
			{
				return_item = ctx.CreateItem(item.DisposesTo.ID);
			}
			ctx.Destroy(citemTransferProposal.Item);
			base.New<CAcceptedIntoBinEvent>(new CAcceptedIntoBinEvent
			{
				ID = citemTransferProposal.ItemData.ID
			});
			CApplianceBin capplianceBin;
			if (base.Require<CApplianceBin>(citemTransferProposal.Destination, out capplianceBin))
			{
				capplianceBin.CurrentAmount++;
				ctx.Set<CApplianceBin>(citemTransferProposal.Destination, capplianceBin);
			}
		}

		// Token: 0x0600139C RID: 5020 RVA: 0x00054530 File Offset: 0x00052730
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = AcceptIntoBin.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x0600139D RID: 5021 RVA: 0x00054554 File Offset: 0x00052754
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadWrite<CItemTransferProposal>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x04001372 RID: 4978
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04001373 RID: 4979
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x020006D3 RID: 1747
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0
		{
			// Token: 0x060013A0 RID: 5024 RVA: 0x000545CC File Offset: 0x000527CC
			internal void OriginalLambdaBody(Entity e, ref CItemTransferProposal proposal)
			{
				if (proposal.Status == ItemTransferStatus.Pruned)
				{
					return;
				}
				Item item;
				if (!this.<>4__this.Data.TryGet<Item>(proposal.ItemData.ID, out item, false))
				{
					return;
				}
				CApplianceBin capplianceBin;
				bool flag = this.<>4__this.Require<CApplianceBin>(proposal.Destination, out capplianceBin);
				bool flag2 = this.<>4__this.Has<CApplianceExternalBin>(proposal.Destination);
				bool flag3 = !this.sink_bins_blocked && item.IsSinkDisposable && this.<>4__this.Has<CApplianceSinkBin>(proposal.Destination);
				if (!flag && !flag2 && !flag3)
				{
					return;
				}
				if (item.DisposesTo != null && (proposal.Flags & TransferFlags.NoReturns) != TransferFlags.Null)
				{
					return;
				}
				if (flag && capplianceBin.Capacity <= capplianceBin.CurrentAmount)
				{
					return;
				}
				if (flag2)
				{
					if (item.IsIndisposable && !item.ItemStorageFlags.HasFlag(ItemStorage.OutsideRubbish))
					{
						return;
					}
				}
				else if (item.IsIndisposable)
				{
					return;
				}
				this.<>4__this.Accept(e, TransferFlags.SpecialInteraction);
			}

			// Token: 0x060013A1 RID: 5025 RVA: 0x000546C6 File Offset: 0x000528C6
			public void ReadFromDisplayClass(ref AcceptIntoBin.<>c__DisplayClass0_0 displayClass)
			{
				this.<>4__this = displayClass.<>4__this;
				this.sink_bins_blocked = displayClass.sink_bins_blocked;
			}

			// Token: 0x060013A2 RID: 5026 RVA: 0x000546E0 File Offset: 0x000528E0
			public void WriteToDisplayClass(ref AcceptIntoBin.<>c__DisplayClass0_0 displayClass)
			{
				displayClass.<>4__this = this.<>4__this;
				displayClass.sink_bins_blocked = this.sink_bins_blocked;
			}

			// Token: 0x060013A4 RID: 5028 RVA: 0x00054710 File Offset: 0x00052910
			public unsafe static void PerformLambda(void* jobStructPtr, void* runtimesPtr, Entity entity)
			{
				ref AcceptIntoBin.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes ptr = ref UnsafeUtility.AsRef<AcceptIntoBin.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes>(runtimesPtr);
				Entity entity2 = ptr.runtime_e.For(entity);
				CItemTransferProposal citemTransferProposal2;
				CItemTransferProposal citemTransferProposal = ptr.runtime_proposal.For(entity, out citemTransferProposal2);
				UnsafeUtility.AsRef<AcceptIntoBin.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobStructPtr).OriginalLambdaBody(entity2, ref citemTransferProposal);
				ptr.runtime_proposal.WriteBack(entity, ref citemTransferProposal, ref citemTransferProposal2);
			}

			// Token: 0x060013A5 RID: 5029 RVA: 0x00054784 File Offset: 0x00052984
			public unsafe void Execute(ComponentSystemBase componentSystem, EntityQuery query)
			{
				AcceptIntoBin.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteWithStructuralChanges(componentSystem, query);
				this._runtimes = &runtimes;
				runtimes._entityProvider.IterateEntities((void*)(&this), (void*)this._runtimes, AcceptIntoBin.<>c__DisplayClass_OnUpdate_LambdaJob0._performLambdaDelegate);
			}

			// Token: 0x060013A6 RID: 5030 RVA: 0x000547CD File Offset: 0x000529CD
			public void ScheduleTimeInitialize(AcceptIntoBin componentSystem, ref AcceptIntoBin.<>c__DisplayClass0_0 displayClass)
			{
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x04001376 RID: 4982
			public AcceptIntoBin <>4__this;

			// Token: 0x04001377 RID: 4983
			public bool sink_bins_blocked;

			// Token: 0x04001378 RID: 4984
			private AcceptIntoBin.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04001379 RID: 4985
			[NativeDisableUnsafePtrRestriction]
			private unsafe AcceptIntoBin.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x0400137A RID: 4986
			public static StructuralChangeEntityProvider.PerformLambdaDelegate _performLambdaDelegate = new StructuralChangeEntityProvider.PerformLambdaDelegate(AcceptIntoBin.<>c__DisplayClass_OnUpdate_LambdaJob0.PerformLambda);

			// Token: 0x020006D4 RID: 1748
			private struct LambdaParameterValueProviders
			{
				// Token: 0x060013A7 RID: 5031 RVA: 0x000547D6 File Offset: 0x000529D6
				public void ScheduleTimeInitialize(AcceptIntoBin componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_proposal.ScheduleTimeInitialize(componentSystem, false);
				}

				// Token: 0x060013A8 RID: 5032 RVA: 0x000547F4 File Offset: 0x000529F4
				public AcceptIntoBin.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteWithStructuralChanges(ComponentSystemBase p0, EntityQuery p1)
				{
					AcceptIntoBin.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = default(AcceptIntoBin.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes);
					runtimes._entityProvider.PrepareToExecuteWithStructuralChanges(p0, p1);
					runtimes.runtime_e = this.forParameter_e.PrepareToExecuteWithStructuralChanges(p0, p1);
					runtimes.runtime_proposal = this.forParameter_proposal.PrepareToExecuteWithStructuralChanges(p0, p1);
					return runtimes;
				}

				// Token: 0x0400137B RID: 4987
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x0400137C RID: 4988
				private LambdaParameterValueProvider_IComponentData<CItemTransferProposal> forParameter_proposal;

				// Token: 0x020006D5 RID: 1749
				public struct Runtimes
				{
					// Token: 0x0400137D RID: 4989
					public StructuralChangeEntityProvider _entityProvider;

					// Token: 0x0400137E RID: 4990
					public LambdaParameterValueProvider_Entity.StructuralChangeRuntime runtime_e;

					// Token: 0x0400137F RID: 4991
					public LambdaParameterValueProvider_IComponentData<CItemTransferProposal>.StructuralChangeRuntime runtime_proposal;
				}
			}
		}
	}
}
