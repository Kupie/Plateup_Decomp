using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000290 RID: 656
	public class TakeFromToolStorage : TransferInteractionProposalSystem
	{
		// Token: 0x060007EC RID: 2028 RVA: 0x00020F8C File Offset: 0x0001F18C
		protected override bool IsPossible(ref InteractionData data)
		{
			this.CreateProposal(data.Target, data.Interactor, false, data.Interactor);
			this.CreateProposal(data.Interactor, data.Target, true, data.Interactor);
			return false;
		}

		// Token: 0x060007ED RID: 2029 RVA: 0x00020FC4 File Offset: 0x0001F1C4
		private void CreateProposal(Entity from, Entity to, bool is_drop, Entity interactor)
		{
			Entity entity = this.DetermineStorageTool(from);
			CItemStorage citemStorage;
			if (!base.Require<CItemStorage>(entity, out citemStorage))
			{
				return;
			}
			if (base.Has<CPreventToolStorageAccess>(entity))
			{
				return;
			}
			bool flag = false;
			CToolInteractionMemory ctoolInteractionMemory;
			if (!base.Has<CPlayer>(to) && base.Require<CToolInteractionMemory>(entity, out ctoolInteractionMemory))
			{
				flag = ctoolInteractionMemory.LastEntity == to && !ctoolInteractionMemory.LastWasDrop;
			}
			DynamicBuffer<CItemStored> dynamicBuffer;
			if (!base.RequireBuffer<CItemStored>(entity, out dynamicBuffer))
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
			base.CreateProposal(interactor, citemStored, from, to, TransferFlags.Interaction | TransferFlags.Storage | TransferFlags.IsUsingToolStorage | (flag ? TransferFlags.TraySwapType : TransferFlags.Null) | (is_drop ? TransferFlags.Drop : TransferFlags.Null), 0);
		}

		// Token: 0x060007EE RID: 2030 RVA: 0x00021094 File Offset: 0x0001F294
		public override void SendTransfer(Entity transfer, Entity acceptance, EntityContext ctx)
		{
			CItemTransferProposal citemTransferProposal;
			if (!base.Require<CItemTransferProposal>(transfer, out citemTransferProposal))
			{
				return;
			}
			Entity entity = this.DetermineStorageTool(citemTransferProposal.Source);
			CItemStorage citemStorage;
			if (!base.Require<CItemStorage>(entity, out citemStorage))
			{
				return;
			}
			DynamicBuffer<CItemStored> dynamicBuffer;
			if (!base.RequireBuffer<CItemStored>(entity, out dynamicBuffer))
			{
				return;
			}
			dynamicBuffer.RemoveAt(citemStorage.ActiveIndex);
			ctx.Remove<CStoredBy>(citemTransferProposal.Item);
		}

		// Token: 0x060007EF RID: 2031 RVA: 0x000210EC File Offset: 0x0001F2EC
		public override void ReceiveResult(Entity result, Entity transfer, Entity acceptance, EntityContext ctx)
		{
			CItemTransferProposal citemTransferProposal;
			if (!base.Require<CItemTransferProposal>(transfer, out citemTransferProposal))
			{
				return;
			}
			Entity entity = this.DetermineStorageTool(citemTransferProposal.Source);
			CItemStorage citemStorage;
			if (!base.Require<CItemStorage>(entity, out citemStorage))
			{
				return;
			}
			DynamicBuffer<CItemStored> dynamicBuffer;
			if (!base.RequireBuffer<CItemStored>(entity, out dynamicBuffer))
			{
				return;
			}
			if (dynamicBuffer.Length <= citemStorage.ActiveIndex)
			{
				dynamicBuffer.Add(result);
			}
			else
			{
				dynamicBuffer.Insert(citemStorage.ActiveIndex, result);
			}
			ctx.Set<CStoredBy>(result, new CStoredBy
			{
				Storage = entity
			});
		}

		// Token: 0x060007F0 RID: 2032 RVA: 0x00021178 File Offset: 0x0001F378
		public override void Tidy(EntityContext ctx, CItemTransferProposal proposal)
		{
			if (proposal.Status == ItemTransferStatus.Resolved)
			{
				Entity entity = this.DetermineStorageTool(proposal.Source);
				ctx.Set<CToolInteractionMemory>(entity, new CToolInteractionMemory
				{
					LastEntity = proposal.Destination,
					LastWasDrop = true
				});
			}
		}

		// Token: 0x060007F1 RID: 2033 RVA: 0x000211C4 File Offset: 0x0001F3C4
		private Entity DetermineStorageTool(Entity entity)
		{
			CToolUser ctoolUser;
			if (base.Require<CToolUser>(entity, out ctoolUser))
			{
				return ctoolUser.CurrentTool;
			}
			CItemHolder citemHolder;
			if (base.Require<CItemHolder>(entity, out citemHolder))
			{
				return citemHolder.HeldItem;
			}
			return default(Entity);
		}

		// Token: 0x060007F3 RID: 2035 RVA: 0x000200A1 File Offset: 0x0001E2A1
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
