using System;
using System.Collections.Generic;
using Unity.Collections;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200042F RID: 1071
	public class TakeForCustomerOrders : TransferProposalSystem
	{
		// Token: 0x06000BCA RID: 3018 RVA: 0x00031118 File Offset: 0x0002F318
		protected override void Initialise()
		{
			base.Initialise();
			this.Buffets = base.GetEntityQuery(new ComponentType[]
			{
				typeof(CProvidesBuffet),
				typeof(CPathable),
				typeof(CEmptyAhead)
			});
			this.TableSets = base.GetEntityQuery(new ComponentType[] { typeof(CTableSet) });
		}

		// Token: 0x06000BCB RID: 3019 RVA: 0x000311A8 File Offset: 0x0002F3A8
		protected override void OnUpdate()
		{
			EntityContext ctx = new EntityContext(base.EntityManager);
			using (NativeArray<Entity> nativeArray = this.Buffets.ToEntityArray(Allocator.Temp))
			{
				using (NativeArray<Entity> nativeArray2 = this.TableSets.ToEntityArray(Allocator.Temp))
				{
					foreach (Entity entity in nativeArray2)
					{
						COccupiedByGroup coccupiedByGroup;
						if (base.Require<COccupiedByGroup>(entity, out coccupiedByGroup))
						{
							DynamicBuffer<CTableSetGrabPoints> dynamicBuffer;
							if (base.Require<CTableSetGrabPoints>(entity, out dynamicBuffer))
							{
								dynamicBuffer.Cache(this._GrabPoints);
								foreach (CTableSetGrabPoints ctableSetGrabPoints in this._GrabPoints)
								{
									this.CreateProposals(ctx, ctableSetGrabPoints.Entity, entity, TransferFlags.OnlyOrderSatisfaction, null);
								}
							}
							DynamicBuffer<CGroupMember> dynamicBuffer2;
							if (base.RequireBuffer<CGroupMember>(coccupiedByGroup, out dynamicBuffer2))
							{
								int length = dynamicBuffer2.Length;
								foreach (Entity entity2 in nativeArray)
								{
									int j;
									int i;
									for (i = 0; i < length; i = j + 1)
									{
										this.CreateProposals(ctx, entity2, entity, TransferFlags.OnlyOrderSatisfaction | TransferFlags.Buffet, delegate(Entity prop)
										{
											ctx.Set<CProposalForMember>(prop, new CProposalForMember
											{
												MemberIndex = i
											});
										});
										j = i;
									}
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x06000BCC RID: 3020 RVA: 0x000313D0 File Offset: 0x0002F5D0
		protected void CreateProposals(EntityContext ctx, Entity from, Entity to, TransferFlags flags, Action<Entity> per_entity = null)
		{
			TakeFromHolder.CreateProposal(typeof(TakeFromHolder), ctx, from, to, flags, default(Entity), per_entity);
			TakeFromProvider.CreateProposal(typeof(TakeFromProvider), ctx, from, to, flags, default(Entity), per_entity);
			TakeFromLooseComponentSplit.CreateProposal(typeof(TakeFromLooseComponentSplit), ctx, from, to, flags, default(Entity), per_entity);
			TakeFromSelfSplit.CreateProposal(typeof(TakeFromSelfSplit), ctx, from, to, flags, default(Entity), per_entity);
			TakeFromExplicitSplit.CreateProposal(typeof(TakeFromExplicitSplit), ctx, from, to, flags, default(Entity), per_entity);
			TakeFromComponentSplit.CreateProposal(typeof(TakeFromComponentSplit), ctx, from, to, flags, default(Entity), per_entity);
			TakeFromCopySplit.CreateProposal(typeof(TakeFromCopySplit), ctx, from, to, flags, default(Entity), per_entity);
		}

		// Token: 0x06000BCD RID: 3021 RVA: 0x0000224F File Offset: 0x0000044F
		public override void SendTransfer(Entity transfer, Entity acceptance, EntityContext ctx)
		{
		}

		// Token: 0x06000BCE RID: 3022 RVA: 0x0000224F File Offset: 0x0000044F
		public override void ReceiveResult(Entity result, Entity transfer, Entity acceptance, EntityContext ctx)
		{
		}

		// Token: 0x06000BCF RID: 3023 RVA: 0x0000224F File Offset: 0x0000044F
		public override void Tidy(EntityContext ctx, CItemTransferProposal proposal)
		{
		}

		// Token: 0x06000BD1 RID: 3025 RVA: 0x000314EC File Offset: 0x0002F6EC
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x04000B30 RID: 2864
		private EntityQuery Buffets;

		// Token: 0x04000B31 RID: 2865
		private EntityQuery TableSets;

		// Token: 0x04000B32 RID: 2866
		private List<CTableSetGrabPoints> _GrabPoints = new List<CTableSetGrabPoints>();
	}
}
