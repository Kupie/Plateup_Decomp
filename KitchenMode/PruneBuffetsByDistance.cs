using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000419 RID: 1049
	[UpdateInGroup(typeof(ItemTransferLatePrune))]
	[UpdateBefore(typeof(HandleBuffetUsers))]
	public class PruneBuffetsByDistance : GenericSystemBase
	{
		// Token: 0x06000B83 RID: 2947 RVA: 0x0002FD00 File Offset: 0x0002DF00
		protected override void Initialise()
		{
			this.BuffetUsers = base.GetEntityQuery(new ComponentType[]
			{
				typeof(CPosition),
				typeof(CBelongsToGroup)
			});
			this.Acceptances = base.GetEntityQuery(new ComponentType[] { typeof(CItemTransferAccept) });
		}

		// Token: 0x06000B84 RID: 2948 RVA: 0x0002FD74 File Offset: 0x0002DF74
		protected override void OnUpdate()
		{
			using (EntityContext entityContext = new EntityContext(base.EntityManager))
			{
				using (EntityLookup<CPosition, CBelongsToGroup, NullType> entityLookup = EntityLookup.Create<CPosition, CBelongsToGroup>(this.BuffetUsers))
				{
					using (EntityLookup<CItemTransferAccept, NullType, NullType> entityLookup2 = EntityLookup.Create<CItemTransferAccept>(this.Acceptances))
					{
						foreach (EntityData<CPosition, CBelongsToGroup, NullType> entityData in entityLookup.Iterate())
						{
							float num = 99999f;
							Entity entity = default(Entity);
							CItemTransferAccept citemTransferAccept = default(CItemTransferAccept);
							foreach (EntityData<CItemTransferAccept, NullType, NullType> entityData2 in entityLookup2.Iterate())
							{
								if (entityData2.Value1.Status != ItemAcceptStatus.Pruned)
								{
									COrderAcceptance corderAcceptance;
									CPartialOrderAcceptance cpartialOrderAcceptance;
									int num2 = (base.Require<COrderAcceptance>(entityData2.Entity, out corderAcceptance) ? corderAcceptance.MemberIndex : (base.Require<CPartialOrderAcceptance>(entityData2.Entity, out cpartialOrderAcceptance) ? cpartialOrderAcceptance.MemberIndex : (-1)));
									CItemTransferProposal citemTransferProposal;
									CPosition cposition;
									if (!(corderAcceptance.Group != entityData.Value2.Group) && num2 == entityData.Value2.IndexInGroup && base.Require<CItemTransferProposal>(entityData2.Value1.Proposal, out citemTransferProposal) && (citemTransferProposal.Flags & TransferFlags.Buffet) != TransferFlags.Null && base.Require<CPosition>(citemTransferProposal.Source, out cposition))
									{
										CItemTransferAccept value = entityData2.Value1;
										value.Status = ItemAcceptStatus.Pruned;
										value.PrunedBy = this;
										entityContext.Set<CItemTransferAccept>(entityData2.Entity, value);
										float sqrMagnitude = (cposition.ForwardPosition - entityData.Value1.Position).sqrMagnitude;
										if (entity == default(Entity) || sqrMagnitude < num)
										{
											entity = entityData2.Entity;
											num = sqrMagnitude;
											citemTransferAccept = entityData2.Value1;
										}
									}
								}
							}
							if (entity != default(Entity))
							{
								entityContext.Set<CItemTransferAccept>(entity, citemTransferAccept);
							}
						}
					}
				}
			}
		}

		// Token: 0x06000B86 RID: 2950 RVA: 0x00009919 File Offset: 0x00007B19
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x04000B07 RID: 2823
		public EntityQuery BuffetUsers;

		// Token: 0x04000B08 RID: 2824
		public EntityQuery Acceptances;
	}
}
