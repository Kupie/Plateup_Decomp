using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200028F RID: 655
	public class TakeFromStorage : TransferInteractionProposalSystem
	{
		// Token: 0x060007E5 RID: 2021 RVA: 0x00020E16 File Offset: 0x0001F016
		protected override bool IsPossible(ref InteractionData data)
		{
			this.CreateProposal(data.Target, data.Interactor, false, data.Interactor);
			this.CreateProposal(data.Interactor, data.Target, true, data.Interactor);
			return false;
		}

		// Token: 0x060007E6 RID: 2022 RVA: 0x00020E4C File Offset: 0x0001F04C
		private void CreateProposal(Entity from, Entity to, bool is_drop, Entity interactor)
		{
			CItemStorage citemStorage;
			if (!base.Require<CItemStorage>(from, out citemStorage))
			{
				return;
			}
			DynamicBuffer<CItemStored> dynamicBuffer;
			if (!base.RequireBuffer<CItemStored>(from, out dynamicBuffer))
			{
				return;
			}
			if (citemStorage.ActiveIndex < 0 || citemStorage.ActiveIndex >= dynamicBuffer.Length)
			{
				return;
			}
			CItemStored citemStored = dynamicBuffer[citemStorage.ActiveIndex];
			CItem citem;
			if (!base.Require<CItem>(citemStored, out citem))
			{
				return;
			}
			base.CreateProposal(interactor, citemStored, from, to, TransferFlags.Interaction | TransferFlags.Storage | (is_drop ? TransferFlags.Drop : TransferFlags.Null), 0);
		}

		// Token: 0x060007E7 RID: 2023 RVA: 0x00020EC8 File Offset: 0x0001F0C8
		public override void SendTransfer(Entity transfer, Entity acceptance, EntityContext ctx)
		{
			CItemTransferProposal citemTransferProposal;
			if (!base.Require<CItemTransferProposal>(transfer, out citemTransferProposal))
			{
				return;
			}
			CItemStorage citemStorage;
			if (!base.Require<CItemStorage>(citemTransferProposal.Source, out citemStorage))
			{
				return;
			}
			DynamicBuffer<CItemStored> dynamicBuffer;
			if (!base.RequireBuffer<CItemStored>(citemTransferProposal.Source, out dynamicBuffer))
			{
				return;
			}
			dynamicBuffer.RemoveAt(citemStorage.ActiveIndex);
			ctx.Remove<CStoredBy>(citemTransferProposal.Item);
		}

		// Token: 0x060007E8 RID: 2024 RVA: 0x00020F20 File Offset: 0x0001F120
		public override void ReceiveResult(Entity result, Entity transfer, Entity acceptance, EntityContext ctx)
		{
			CItemTransferProposal citemTransferProposal;
			if (!base.Require<CItemTransferProposal>(transfer, out citemTransferProposal))
			{
				return;
			}
			CItemStorage citemStorage;
			if (!base.Require<CItemStorage>(citemTransferProposal.Source, out citemStorage))
			{
				return;
			}
			DynamicBuffer<CItemStored> dynamicBuffer;
			if (!base.RequireBuffer<CItemStored>(citemTransferProposal.Source, out dynamicBuffer))
			{
				return;
			}
			dynamicBuffer[citemStorage.ActiveIndex] = result;
			ctx.Set<CStoredBy>(result, new CStoredBy
			{
				Storage = citemTransferProposal.Source
			});
		}

		// Token: 0x060007E9 RID: 2025 RVA: 0x000034D0 File Offset: 0x000016D0
		public override void Tidy(EntityContext ctx, CItemTransferProposal proposal)
		{
		}

		// Token: 0x060007EB RID: 2027 RVA: 0x000200A1 File Offset: 0x0001E2A1
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
