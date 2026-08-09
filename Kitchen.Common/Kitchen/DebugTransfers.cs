using System;
using System.Collections.Generic;
using KitchenData;
using Platforms;
using Unity.Collections;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000268 RID: 616
	[UpdateInGroup(typeof(ItemTransferResolve))]
	public class DebugTransfers : GenericSystemBase
	{
		// Token: 0x06000769 RID: 1897 RVA: 0x0001EB88 File Offset: 0x0001CD88
		protected override void Initialise()
		{
			this.Proposals = base.GetEntityQuery(new ComponentType[] { typeof(CItemTransferProposal) });
			this.Acceptances = base.GetEntityQuery(new ComponentType[] { typeof(CItemTransferAccept) });
		}

		// Token: 0x0600076A RID: 1898 RVA: 0x0001EBE8 File Offset: 0x0001CDE8
		protected override void OnUpdate()
		{
			if (!PlatformSettings.IsEditor)
			{
				return;
			}
			DebugTransfers.ProposalList.Clear();
			using (NativeArray<Entity> nativeArray = this.Proposals.ToEntityArray(Allocator.Temp))
			{
				using (NativeArray<Entity> nativeArray2 = this.Acceptances.ToEntityArray(Allocator.Temp))
				{
					foreach (Entity entity in nativeArray)
					{
						CItemTransferProposal citemTransferProposal;
						base.Require<CItemTransferProposal>(entity, out citemTransferProposal);
						DebugTransfers.ProposalList.Add(new DebugTransfers.Proposal
						{
							Entity = entity,
							ProposalSystemName = SystemReference.GetName(citemTransferProposal.ResolutionSystem),
							Source = this.GetDescription(citemTransferProposal.Source),
							Destination = this.GetDescription(citemTransferProposal.Destination),
							Item = this.GetDescription(citemTransferProposal.Item),
							Flags = citemTransferProposal.Flags,
							PrunedBy = SystemReference.GetName(citemTransferProposal.PrunedBy),
							Data = citemTransferProposal,
							Acceptances = new List<DebugTransfers.Acceptance>()
						});
					}
					foreach (Entity entity2 in nativeArray2)
					{
						CItemTransferAccept citemTransferAccept;
						base.Require<CItemTransferAccept>(entity2, out citemTransferAccept);
						CItemTransferProposal citemTransferProposal2;
						base.Require<CItemTransferProposal>(citemTransferAccept.Proposal, out citemTransferProposal2);
						foreach (DebugTransfers.Proposal proposal in DebugTransfers.ProposalList)
						{
							if (proposal.Entity == citemTransferAccept.Proposal)
							{
								proposal.Acceptances.Add(new DebugTransfers.Acceptance
								{
									Entity = entity2.ToString(),
									ProposalSystemName = SystemReference.GetName(citemTransferProposal2.ResolutionSystem),
									AcceptanceSystemName = SystemReference.GetName(citemTransferAccept.ResolutionSystem),
									Flags = citemTransferAccept.Flags,
									PrunedBy = SystemReference.GetName(citemTransferAccept.PrunedBy),
									Data = citemTransferAccept
								});
							}
						}
					}
				}
			}
		}

		// Token: 0x0600076B RID: 1899 RVA: 0x0001EEC4 File Offset: 0x0001D0C4
		public string GetDescription(Entity e)
		{
			if (base.Has<CPlayer>(e))
			{
				return "Player(" + e.ToString() + ")";
			}
			CAppliance cappliance;
			Appliance appliance;
			if (base.Require<CAppliance>(e, out cappliance) && GameData.Main.TryGet<Appliance>(cappliance, out appliance, false))
			{
				return appliance.Name + "(" + e.ToString() + ")";
			}
			CItem citem;
			Item item;
			if (base.Require<CItem>(e, out citem) && GameData.Main.TryGet<Item>(citem, out item, false))
			{
				return item.name + "(" + e.ToString() + ")";
			}
			return "?(" + e.ToString() + ")";
		}

		// Token: 0x0600076E RID: 1902 RVA: 0x00002661 File Offset: 0x00000861
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x04000668 RID: 1640
		private EntityQuery Proposals;

		// Token: 0x04000669 RID: 1641
		private EntityQuery Acceptances;

		// Token: 0x0400066A RID: 1642
		public static List<DebugTransfers.Proposal> ProposalList = new List<DebugTransfers.Proposal>();

		// Token: 0x02000269 RID: 617
		public struct Proposal
		{
			// Token: 0x0400066B RID: 1643
			public Entity Entity;

			// Token: 0x0400066C RID: 1644
			public string ProposalSystemName;

			// Token: 0x0400066D RID: 1645
			public string Source;

			// Token: 0x0400066E RID: 1646
			public string Destination;

			// Token: 0x0400066F RID: 1647
			public string Item;

			// Token: 0x04000670 RID: 1648
			public TransferFlags Flags;

			// Token: 0x04000671 RID: 1649
			public string PrunedBy;

			// Token: 0x04000672 RID: 1650
			public CItemTransferProposal Data;

			// Token: 0x04000673 RID: 1651
			public List<DebugTransfers.Acceptance> Acceptances;
		}

		// Token: 0x0200026A RID: 618
		public struct Acceptance
		{
			// Token: 0x04000674 RID: 1652
			public string Entity;

			// Token: 0x04000675 RID: 1653
			public string ProposalSystemName;

			// Token: 0x04000676 RID: 1654
			public string AcceptanceSystemName;

			// Token: 0x04000677 RID: 1655
			public TransferFlags Flags;

			// Token: 0x04000678 RID: 1656
			public string PrunedBy;

			// Token: 0x04000679 RID: 1657
			public CItemTransferAccept Data;
		}
	}
}
