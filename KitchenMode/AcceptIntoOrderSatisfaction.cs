using System;
using KitchenData;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020003FB RID: 1019
	public class AcceptIntoOrderSatisfaction : TransferAcceptSystem
	{
		// Token: 0x06000B34 RID: 2868 RVA: 0x0002E1B8 File Offset: 0x0002C3B8
		public Entity GetProposalTableSet(CItemTransferProposal proposal)
		{
			CPartOfTableSet cpartOfTableSet;
			if (base.Require<CPartOfTableSet>(proposal.Destination, out cpartOfTableSet))
			{
				return cpartOfTableSet.TableSet;
			}
			if (base.Has<CTableSet>(proposal.Destination))
			{
				return proposal.Destination;
			}
			return default(Entity);
		}

		// Token: 0x06000B35 RID: 2869 RVA: 0x0002E1FC File Offset: 0x0002C3FC
		protected override void OnUpdate()
		{
			AcceptIntoOrderSatisfaction.<>c__DisplayClass1_0 CS$<>8__locals1 = default(AcceptIntoOrderSatisfaction.<>c__DisplayClass1_0);
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.ctx = EntityContext.WithTemporaryBuffer(base.EntityManager);
			try
			{
				CS$<>8__locals1.restaurant_status = base.GetOrCreate<SGlobalStatusList>();
				ForEachLambdaJobDescription entities = base.Entities;
				AcceptIntoOrderSatisfaction.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(AcceptIntoOrderSatisfaction.<>c__DisplayClass_OnUpdate_LambdaJob0);
				<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = AcceptIntoOrderSatisfaction.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
				this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<AcceptIntoOrderSatisfaction.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
				}
				finally
				{
					this.<>OnUpdate_LambdaJob0_profilerMarker.End();
				}
				<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
			}
			finally
			{
				((IDisposable)CS$<>8__locals1.ctx).Dispose();
			}
		}

		// Token: 0x06000B36 RID: 2870 RVA: 0x0002E2EC File Offset: 0x0002C4EC
		public override void AcceptTransfer(Entity proposal_entity, Entity acceptance, EntityContext ctx, out Entity return_item)
		{
			return_item = default(Entity);
			COrderAcceptance corderAcceptance;
			if (!base.Require<COrderAcceptance>(acceptance, out corderAcceptance))
			{
				return;
			}
			return_item = corderAcceptance.Leftovers;
			CItemTransferProposal citemTransferProposal;
			if (!base.Require<CItemTransferProposal>(proposal_entity, out citemTransferProposal))
			{
				return;
			}
			Entity proposalTableSet = this.GetProposalTableSet(citemTransferProposal);
			COccupiedByGroup coccupiedByGroup;
			if (!base.Require<COccupiedByGroup>(proposalTableSet, out coccupiedByGroup))
			{
				return;
			}
			DynamicBuffer<CWaitingForItem> dynamicBuffer;
			if (!base.RequireBuffer<CWaitingForItem>(coccupiedByGroup, out dynamicBuffer))
			{
				return;
			}
			if (corderAcceptance.OrderIndex < 0 || corderAcceptance.OrderIndex >= dynamicBuffer.Length)
			{
				return;
			}
			CWaitingForItem cwaitingForItem = dynamicBuffer[corderAcceptance.OrderIndex];
			cwaitingForItem.Satisfied = true;
			dynamicBuffer[corderAcceptance.OrderIndex] = cwaitingForItem;
			COriginalOrderBeforePiecemeal coriginalOrderBeforePiecemeal;
			CItem citem;
			if (base.Require<COriginalOrderBeforePiecemeal>(cwaitingForItem.Item, out coriginalOrderBeforePiecemeal) && base.Require<CItem>(cwaitingForItem.Item, out citem))
			{
				citem.Items = coriginalOrderBeforePiecemeal.OriginalItems;
				ctx.Set<CItem>(cwaitingForItem.Item, citem);
				corderAcceptance.OrderedItem = new CItem
				{
					ID = coriginalOrderBeforePiecemeal.ItemID,
					Items = coriginalOrderBeforePiecemeal.OriginalItems
				};
				ctx.Set<COrderAcceptance>(acceptance, corderAcceptance);
			}
			if (corderAcceptance.AlwaysSatisfyAnything || corderAcceptance.ProvidedSide != 0)
			{
				for (int i = 1; i < dynamicBuffer.Length; i++)
				{
					int num = (i + corderAcceptance.OrderIndex) % dynamicBuffer.Length;
					if (!dynamicBuffer[num].Satisfied)
					{
						bool flag = corderAcceptance.AlwaysSatisfyAnything && dynamicBuffer[num].IsSide && dynamicBuffer[num].MemberIndex == corderAcceptance.MemberIndex;
						bool flag2 = dynamicBuffer[num].ItemID == corderAcceptance.ProvidedSide;
						if (flag || flag2)
						{
							CWaitingForItem cwaitingForItem2 = dynamicBuffer[num];
							CWaitingForItem cwaitingForItem3 = dynamicBuffer[num];
							cwaitingForItem3.Satisfied = true;
							dynamicBuffer[num] = cwaitingForItem3;
							Entity entity = ctx.CreateEntity();
							ctx.Set<COrderAcceptance>(entity, new COrderAcceptance
							{
								OrderIndex = num,
								MaxSharers = corderAcceptance.MaxSharers,
								DeliveredItem = cwaitingForItem2.ItemID,
								CreditDish = cwaitingForItem2.SourceMenuItem,
								Group = coccupiedByGroup,
								TableSet = proposalTableSet,
								ProvidedSide = 0,
								AlwaysSatisfyAnything = corderAcceptance.AlwaysSatisfyAnything,
								Source = corderAcceptance.Source,
								IsSide = true,
								OrderedItem = base.GetOrDefault<CItem>(cwaitingForItem3.Item)
							});
							break;
						}
					}
				}
			}
			ctx.Destroy(citemTransferProposal.Item);
		}

		// Token: 0x06000B38 RID: 2872 RVA: 0x0002E57F File Offset: 0x0002C77F
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = AcceptIntoOrderSatisfaction.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			AcceptIntoOrderSatisfaction.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(AcceptIntoOrderSatisfaction.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000B39 RID: 2873 RVA: 0x0002E5B4 File Offset: 0x0002C7B4
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadWrite<CItemTransferProposal>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x04000AB8 RID: 2744
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000AB9 RID: 2745
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x020003FD RID: 1021
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
		{
			// Token: 0x06000B3C RID: 2876 RVA: 0x0002E62C File Offset: 0x0002C82C
			internal void OriginalLambdaBody(Entity e, ref CItemTransferProposal proposal)
			{
				if (proposal.Status == ItemTransferStatus.Pruned)
				{
					return;
				}
				Entity proposalTableSet = this.<>4__this.GetProposalTableSet(proposal);
				COccupiedByGroup coccupiedByGroup;
				if (!this.<>4__this.Require<COccupiedByGroup>(proposalTableSet, out coccupiedByGroup))
				{
					return;
				}
				DynamicBuffer<CWaitingForItem> dynamicBuffer;
				if (!this.<>4__this.RequireBuffer<CWaitingForItem>(coccupiedByGroup, out dynamicBuffer))
				{
					return;
				}
				CProposalForMember cproposalForMember;
				bool flag = this.<>4__this.Require<CProposalForMember>(e, out cproposalForMember);
				CCustomerSettings orDefault = this.<>4__this.GetOrDefault<CCustomerSettings>(coccupiedByGroup);
				for (int i = 0; i < dynamicBuffer.Length; i++)
				{
					CWaitingForItem cwaitingForItem = dynamicBuffer[i];
					if (!cwaitingForItem.Satisfied && (!flag || cwaitingForItem.MemberIndex == cproposalForMember.MemberIndex))
					{
						bool flag2 = this.<>4__this.Has<CSatisfyAnyOrder>(proposal.Item);
						Entity entity = default(Entity);
						int num = proposal.ItemType;
						int num2;
						if (!OrderingHelpers.IsRequestSatisfied(this.ctx, cwaitingForItem.Item, proposal.Item, out num2) && !flag2)
						{
							CItem citem;
							if (!this.<>4__this.Require<CItem>(cwaitingForItem.Item, out citem) || !OrderingHelpers.AttemptTakeSideFrom(this.ctx, citem, proposal.ItemData, out entity))
							{
								goto IL_02A1;
							}
							num = citem.ID;
						}
						int num3 = i;
						if (this.restaurant_status.Has(RestaurantStatus.RandomOrderSatisfaction))
						{
							int num4 = OrderingHelpers.FindRandomUnsatisfiedOrder(dynamicBuffer);
							num3 = ((num4 >= 0) ? num4 : num3);
						}
						CWaitingForItem cwaitingForItem2 = dynamicBuffer[num3];
						Item item;
						bool flag3 = this.<>4__this.Data.TryGet<Item>(cwaitingForItem2.ItemID, out item, false);
						int num5 = (flag3 ? item.MaxOrderSharers : 0);
						num5 = Mathf.Max(num5, orDefault.Ordering.MinimumShare);
						Entity entity2 = this.<>4__this.Accept(this.ctx, e, TransferFlags.OrderSatisfaction);
						this.ctx.Set<COrderAcceptance>(entity2, new COrderAcceptance
						{
							OrderIndex = num3,
							MemberIndex = cwaitingForItem.MemberIndex,
							MaxSharers = num5,
							DeliveredItem = num,
							CreditDish = ((flag3 && item.CreditSourceDish != null) ? item.CreditSourceDish.ID : cwaitingForItem.SourceMenuItem),
							Group = coccupiedByGroup,
							TableSet = proposalTableSet,
							ProvidedSide = num2,
							AlwaysSatisfyAnything = flag2,
							Source = proposal.Source,
							Leftovers = entity,
							IsSide = cwaitingForItem2.IsSide,
							OrderedItem = this.<>4__this.GetOrDefault<CItem>(cwaitingForItem2.Item)
						});
						this.ctx.Set<CTransferRequiresUnblockedEntity>(entity2, new CTransferRequiresUnblockedEntity
						{
							Entity = coccupiedByGroup
						});
						return;
					}
					IL_02A1:;
				}
			}

			// Token: 0x06000B3D RID: 2877 RVA: 0x0002E8EE File Offset: 0x0002CAEE
			public void ReadFromDisplayClass(ref AcceptIntoOrderSatisfaction.<>c__DisplayClass1_0 displayClass)
			{
				this.<>4__this = displayClass.<>4__this;
				this.ctx = displayClass.ctx;
				this.restaurant_status = displayClass.restaurant_status;
			}

			// Token: 0x06000B3E RID: 2878 RVA: 0x0002E914 File Offset: 0x0002CB14
			public void WriteToDisplayClass(ref AcceptIntoOrderSatisfaction.<>c__DisplayClass1_0 displayClass)
			{
				displayClass.<>4__this = this.<>4__this;
				displayClass.ctx = this.ctx;
				displayClass.restaurant_status = this.restaurant_status;
			}

			// Token: 0x06000B3F RID: 2879 RVA: 0x0002E93C File Offset: 0x0002CB3C
			public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
			{
				AcceptIntoOrderSatisfaction.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
				this._runtimes = &runtimes;
				this.IterateEntities(ref chunk, ref *this._runtimes);
			}

			// Token: 0x06000B40 RID: 2880 RVA: 0x0002E980 File Offset: 0x0002CB80
			public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref AcceptIntoOrderSatisfaction.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
			{
				int count = chunk.Count;
				for (int i = 0; i < count; i++)
				{
					this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_proposal.For(i));
				}
			}

			// Token: 0x06000B41 RID: 2881 RVA: 0x0002E9E4 File Offset: 0x0002CBE4
			public void ScheduleTimeInitialize(AcceptIntoOrderSatisfaction componentSystem, ref AcceptIntoOrderSatisfaction.<>c__DisplayClass1_0 displayClass)
			{
				this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x06000B42 RID: 2882 RVA: 0x0002E9FC File Offset: 0x0002CBFC
			public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
			{
				ref AcceptIntoOrderSatisfaction.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<AcceptIntoOrderSatisfaction.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
				(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
			}

			// Token: 0x04000ABD RID: 2749
			public AcceptIntoOrderSatisfaction <>4__this;

			// Token: 0x04000ABE RID: 2750
			public EntityContext ctx;

			// Token: 0x04000ABF RID: 2751
			public SGlobalStatusList restaurant_status;

			// Token: 0x04000AC0 RID: 2752
			private AcceptIntoOrderSatisfaction.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000AC1 RID: 2753
			[NativeDisableUnsafePtrRestriction]
			private unsafe AcceptIntoOrderSatisfaction.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000AC2 RID: 2754
			static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

			// Token: 0x020003FE RID: 1022
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000B43 RID: 2883 RVA: 0x0002EA1D File Offset: 0x0002CC1D
				public void ScheduleTimeInitialize(AcceptIntoOrderSatisfaction componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_proposal.ScheduleTimeInitialize(componentSystem, false);
				}

				// Token: 0x06000B44 RID: 2884 RVA: 0x0002EA3C File Offset: 0x0002CC3C
				public AcceptIntoOrderSatisfaction.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
				{
					return new AcceptIntoOrderSatisfaction.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
					{
						runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
						runtime_proposal = this.forParameter_proposal.PrepareToExecuteOnEntitiesIn(ref p0)
					};
				}

				// Token: 0x04000AC3 RID: 2755
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000AC4 RID: 2756
				private LambdaParameterValueProvider_IComponentData<CItemTransferProposal> forParameter_proposal;

				// Token: 0x020003FF RID: 1023
				public struct Runtimes
				{
					// Token: 0x04000AC5 RID: 2757
					public LambdaParameterValueProvider_Entity.Runtime runtime_e;

					// Token: 0x04000AC6 RID: 2758
					public LambdaParameterValueProvider_IComponentData<CItemTransferProposal>.Runtime runtime_proposal;
				}
			}
		}
	}
}
