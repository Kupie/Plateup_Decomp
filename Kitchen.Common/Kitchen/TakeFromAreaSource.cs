using System;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x02000283 RID: 643
	[UpdateInGroup(typeof(ItemTransferPropose))]
	public class TakeFromAreaSource : TransferProposalSystem
	{
		// Token: 0x06000798 RID: 1944 RVA: 0x0001F5C0 File Offset: 0x0001D7C0
		protected override void Initialise()
		{
			this.Sources = base.GetEntityQuery(new ComponentType[]
			{
				typeof(CItemProvider),
				typeof(CItemAreaSource),
				typeof(CPosition)
			});
			base.RequireForUpdate(this.Sources);
		}

		// Token: 0x06000799 RID: 1945 RVA: 0x0001F630 File Offset: 0x0001D830
		protected override void OnUpdate()
		{
			TakeFromAreaSource.<>c__DisplayClass2_0 CS$<>8__locals1 = default(TakeFromAreaSource.<>c__DisplayClass2_0);
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.sources = this.Sources.ToEntityArray(Allocator.Temp);
			try
			{
				CS$<>8__locals1.source_components = this.Sources.ToComponentDataArray<CItemAreaSource>(Allocator.Temp);
				try
				{
					CS$<>8__locals1.source_provider = this.Sources.ToComponentDataArray<CItemProvider>(Allocator.Temp);
					try
					{
						CS$<>8__locals1.source_positions = this.Sources.ToComponentDataArray<CPosition>(Allocator.Temp);
						try
						{
							CS$<>8__locals1.ctx = new EntityContext(base.EntityManager);
							CS$<>8__locals1.flags = TransferFlags.RequireMerge | TransferFlags.NoReturns | TransferFlags.Provider;
							ForEachLambdaJobDescription entities = base.Entities;
							TakeFromAreaSource.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(TakeFromAreaSource.<>c__DisplayClass_OnUpdate_LambdaJob0);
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
						finally
						{
							((IDisposable)CS$<>8__locals1.source_positions).Dispose();
						}
					}
					finally
					{
						((IDisposable)CS$<>8__locals1.source_provider).Dispose();
					}
				}
				finally
				{
					((IDisposable)CS$<>8__locals1.source_components).Dispose();
				}
			}
			finally
			{
				((IDisposable)CS$<>8__locals1.sources).Dispose();
			}
		}

		// Token: 0x0600079A RID: 1946 RVA: 0x0001F828 File Offset: 0x0001DA28
		public override void SendTransfer(Entity transfer, Entity acceptance, EntityContext ctx)
		{
			CItemTransferProposal citemTransferProposal;
			if (!base.Require<CItemTransferProposal>(transfer, out citemTransferProposal))
			{
				return;
			}
			CItemProvider citemProvider;
			if (!base.Require<CItemProvider>(citemTransferProposal.Source, out citemProvider))
			{
				return;
			}
			if (citemProvider.Maximum > 0)
			{
				citemProvider.Available--;
				base.SetComponent<CItemProvider>(citemTransferProposal.Source, citemProvider);
			}
		}

		// Token: 0x0600079B RID: 1947 RVA: 0x000034D0 File Offset: 0x000016D0
		public override void ReceiveResult(Entity result, Entity transfer, Entity acceptance, EntityContext ctx)
		{
		}

		// Token: 0x0600079C RID: 1948 RVA: 0x0001F874 File Offset: 0x0001DA74
		public override void Tidy(EntityContext ctx, CItemTransferProposal proposal)
		{
			if (proposal.Status != ItemTransferStatus.Resolved)
			{
				ctx.Destroy(proposal.Item);
			}
		}

		// Token: 0x0600079E RID: 1950 RVA: 0x0001F894 File Offset: 0x0001DA94
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = TakeFromAreaSource.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x0600079F RID: 1951 RVA: 0x0001F8B8 File Offset: 0x0001DAB8
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadOnly<CItem>(),
				ComponentType.ReadOnly<CHeldBy>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x040006CC RID: 1740
		private EntityQuery Sources;

		// Token: 0x040006CD RID: 1741
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x040006CE RID: 1742
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x02000285 RID: 645
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0
		{
			// Token: 0x060007A2 RID: 1954 RVA: 0x0001F940 File Offset: 0x0001DB40
			internal void OriginalLambdaBody(Entity item, in CItem item_data, in CHeldBy holder)
			{
				CPosition cposition;
				if (!this.<>4__this.Require<CPosition>(holder, out cposition))
				{
					return;
				}
				for (int i = 0; i < this.source_components.Length; i++)
				{
					Entity entity = this.sources[i];
					CItemAreaSource citemAreaSource = this.source_components[i];
					CItemProvider citemProvider = this.source_provider[i];
					if ((this.source_positions[i].Position - cposition.Position).sqrMagnitude < citemAreaSource.Range * citemAreaSource.Range)
					{
						TransferProposalSystem.CreateProposal(this.ctx, this.<>4__this, this.ctx.CreateItemGroup(citemProvider.ProvidedItem, citemProvider.ProvidedComponents, false, false), entity, holder, this.flags, 0);
					}
				}
			}

			// Token: 0x060007A3 RID: 1955 RVA: 0x0001FA28 File Offset: 0x0001DC28
			public void ReadFromDisplayClass(ref TakeFromAreaSource.<>c__DisplayClass2_0 displayClass)
			{
				this.<>4__this = displayClass.<>4__this;
				this.sources = displayClass.sources;
				this.source_components = displayClass.source_components;
				this.source_provider = displayClass.source_provider;
				this.source_positions = displayClass.source_positions;
				this.ctx = displayClass.ctx;
				this.flags = displayClass.flags;
			}

			// Token: 0x060007A4 RID: 1956 RVA: 0x0001FA8C File Offset: 0x0001DC8C
			public void WriteToDisplayClass(ref TakeFromAreaSource.<>c__DisplayClass2_0 displayClass)
			{
				displayClass.<>4__this = this.<>4__this;
				displayClass.sources = this.sources;
				displayClass.source_components = this.source_components;
				displayClass.source_provider = this.source_provider;
				displayClass.source_positions = this.source_positions;
				displayClass.ctx = this.ctx;
				displayClass.flags = this.flags;
			}

			// Token: 0x060007A6 RID: 1958 RVA: 0x0001FB00 File Offset: 0x0001DD00
			public unsafe static void PerformLambda(void* jobStructPtr, void* runtimesPtr, Entity entity)
			{
				ref TakeFromAreaSource.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes ptr = ref UnsafeUtility.AsRef<TakeFromAreaSource.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes>(runtimesPtr);
				Entity entity2 = ptr.runtime_item.For(entity);
				CItem citem2;
				CItem citem = ptr.runtime_item_data.For(entity, out citem2);
				CHeldBy cheldBy2;
				CHeldBy cheldBy = ptr.runtime_holder.For(entity, out cheldBy2);
				UnsafeUtility.AsRef<TakeFromAreaSource.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobStructPtr).OriginalLambdaBody(entity2, in citem, in cheldBy);
			}

			// Token: 0x060007A7 RID: 1959 RVA: 0x0001FB78 File Offset: 0x0001DD78
			public unsafe void Execute(ComponentSystemBase componentSystem, EntityQuery query)
			{
				TakeFromAreaSource.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteWithStructuralChanges(componentSystem, query);
				this._runtimes = &runtimes;
				runtimes._entityProvider.IterateEntities((void*)(&this), (void*)this._runtimes, TakeFromAreaSource.<>c__DisplayClass_OnUpdate_LambdaJob0._performLambdaDelegate);
			}

			// Token: 0x060007A8 RID: 1960 RVA: 0x0001FBC1 File Offset: 0x0001DDC1
			public void ScheduleTimeInitialize(TakeFromAreaSource componentSystem, ref TakeFromAreaSource.<>c__DisplayClass2_0 displayClass)
			{
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x040006D6 RID: 1750
			public TakeFromAreaSource <>4__this;

			// Token: 0x040006D7 RID: 1751
			public NativeArray<Entity> sources;

			// Token: 0x040006D8 RID: 1752
			public NativeArray<CItemAreaSource> source_components;

			// Token: 0x040006D9 RID: 1753
			public NativeArray<CItemProvider> source_provider;

			// Token: 0x040006DA RID: 1754
			public NativeArray<CPosition> source_positions;

			// Token: 0x040006DB RID: 1755
			public EntityContext ctx;

			// Token: 0x040006DC RID: 1756
			public TransferFlags flags;

			// Token: 0x040006DD RID: 1757
			private TakeFromAreaSource.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x040006DE RID: 1758
			[NativeDisableUnsafePtrRestriction]
			private unsafe TakeFromAreaSource.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x040006DF RID: 1759
			public static StructuralChangeEntityProvider.PerformLambdaDelegate _performLambdaDelegate = new StructuralChangeEntityProvider.PerformLambdaDelegate(TakeFromAreaSource.<>c__DisplayClass_OnUpdate_LambdaJob0.PerformLambda);

			// Token: 0x02000286 RID: 646
			private struct LambdaParameterValueProviders
			{
				// Token: 0x060007A9 RID: 1961 RVA: 0x0001FBCA File Offset: 0x0001DDCA
				public void ScheduleTimeInitialize(TakeFromAreaSource componentSystem)
				{
					this.forParameter_item.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_item_data.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_holder.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x060007AA RID: 1962 RVA: 0x0001FBF4 File Offset: 0x0001DDF4
				public TakeFromAreaSource.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteWithStructuralChanges(ComponentSystemBase p0, EntityQuery p1)
				{
					TakeFromAreaSource.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = default(TakeFromAreaSource.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes);
					runtimes._entityProvider.PrepareToExecuteWithStructuralChanges(p0, p1);
					runtimes.runtime_item = this.forParameter_item.PrepareToExecuteWithStructuralChanges(p0, p1);
					runtimes.runtime_item_data = this.forParameter_item_data.PrepareToExecuteWithStructuralChanges(p0, p1);
					runtimes.runtime_holder = this.forParameter_holder.PrepareToExecuteWithStructuralChanges(p0, p1);
					return runtimes;
				}

				// Token: 0x040006E0 RID: 1760
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_item;

				// Token: 0x040006E1 RID: 1761
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CItem> forParameter_item_data;

				// Token: 0x040006E2 RID: 1762
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CHeldBy> forParameter_holder;

				// Token: 0x02000287 RID: 647
				public struct Runtimes
				{
					// Token: 0x040006E3 RID: 1763
					public StructuralChangeEntityProvider _entityProvider;

					// Token: 0x040006E4 RID: 1764
					public LambdaParameterValueProvider_Entity.StructuralChangeRuntime runtime_item;

					// Token: 0x040006E5 RID: 1765
					public LambdaParameterValueProvider_IComponentData<CItem>.StructuralChangeRuntime runtime_item_data;

					// Token: 0x040006E6 RID: 1766
					public LambdaParameterValueProvider_IComponentData<CHeldBy>.StructuralChangeRuntime runtime_holder;
				}
			}
		}
	}
}
