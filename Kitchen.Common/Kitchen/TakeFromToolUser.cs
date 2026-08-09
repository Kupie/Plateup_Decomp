using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000291 RID: 657
	public class TakeFromToolUser : TransferInteractionProposalSystem
	{
		// Token: 0x17000059 RID: 89
		// (get) Token: 0x060007F4 RID: 2036 RVA: 0x0000E0F0 File Offset: 0x0000C2F0
		protected override InteractionType RequiredType
		{
			get
			{
				return InteractionType.Act;
			}
		}

		// Token: 0x060007F5 RID: 2037 RVA: 0x000211FE File Offset: 0x0001F3FE
		protected override bool IsPossible(ref InteractionData data)
		{
			this.CreateProposal(data.Target, data.Interactor, false, data.Interactor);
			this.CreateProposal(data.Interactor, data.Target, true, data.Interactor);
			return false;
		}

		// Token: 0x060007F6 RID: 2038 RVA: 0x00021234 File Offset: 0x0001F434
		private void CreateProposal(Entity from, Entity to, bool is_drop, Entity interactor)
		{
			CToolUser ctoolUser;
			CEquippableTool cequippableTool;
			if (!base.Require<CToolUser>(from, out ctoolUser) || !base.Require<CEquippableTool>(ctoolUser.CurrentTool, out cequippableTool))
			{
				return;
			}
			base.CreateProposal(interactor, ctoolUser.CurrentTool, from, to, TransferFlags.Interaction | TransferFlags.NoReturns | TransferFlags.ToolSlot | (is_drop ? TransferFlags.Drop : TransferFlags.Null), 0);
		}

		// Token: 0x060007F7 RID: 2039 RVA: 0x00021280 File Offset: 0x0001F480
		public override void SendTransfer(Entity transfer, Entity acceptance, EntityContext ctx)
		{
			CItemTransferProposal citemTransferProposal;
			if (!base.Require<CItemTransferProposal>(transfer, out citemTransferProposal))
			{
				return;
			}
			CToolUser ctoolUser;
			if (!base.Require<CToolUser>(citemTransferProposal.Source, out ctoolUser))
			{
				return;
			}
			ctx.Set<CToolUser>(citemTransferProposal.Source, default(CToolUser));
			ctx.Set<CToolInUse>(ctoolUser.CurrentTool, default(CToolInUse));
		}

		// Token: 0x060007F8 RID: 2040 RVA: 0x000212D8 File Offset: 0x0001F4D8
		public override void ReceiveResult(Entity result, Entity transfer, Entity acceptance, EntityContext ctx)
		{
			CItemTransferProposal citemTransferProposal;
			if (!base.Require<CItemTransferProposal>(transfer, out citemTransferProposal))
			{
				return;
			}
			CToolUser ctoolUser;
			if (!base.Require<CToolUser>(citemTransferProposal.Source, out ctoolUser))
			{
				return;
			}
			Entity source = citemTransferProposal.Source;
			ctoolUser = new CToolUser
			{
				CurrentTool = result
			};
			ctx.Set<CToolUser>(source, ctoolUser);
			ctx.Set<CToolInUse>(result, new CToolInUse
			{
				User = citemTransferProposal.Source
			});
		}

		// Token: 0x060007F9 RID: 2041 RVA: 0x000034D0 File Offset: 0x000016D0
		public override void Tidy(EntityContext ctx, CItemTransferProposal proposal)
		{
		}

		// Token: 0x060007FB RID: 2043 RVA: 0x000200A1 File Offset: 0x0001E2A1
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
