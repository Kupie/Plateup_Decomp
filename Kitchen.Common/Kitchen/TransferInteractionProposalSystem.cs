using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000294 RID: 660
	[UpdateInGroup(typeof(ItemTransferPropose))]
	public abstract class TransferInteractionProposalSystem : InteractionSystem, ISendTransfers
	{
		// Token: 0x1700005A RID: 90
		// (get) Token: 0x06000807 RID: 2055 RVA: 0x000031ED File Offset: 0x000013ED
		protected override bool UseImmediateContext
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x06000808 RID: 2056 RVA: 0x000031ED File Offset: 0x000013ED
		protected override InteractionType RequiredType
		{
			get
			{
				return InteractionType.Grab;
			}
		}

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x06000809 RID: 2057 RVA: 0x00002676 File Offset: 0x00000876
		protected override InteractionMode RequiredMode
		{
			get
			{
				return InteractionMode.Items;
			}
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x0600080A RID: 2058 RVA: 0x000031ED File Offset: 0x000013ED
		protected override bool AllowTransferOnly
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0600080B RID: 2059 RVA: 0x000214A3 File Offset: 0x0001F6A3
		protected override EntityContext CreateContext()
		{
			return new EntityContext(base.EntityManager);
		}

		// Token: 0x0600080C RID: 2060 RVA: 0x000034D0 File Offset: 0x000016D0
		protected override void CompleteContext(EntityContext ctx)
		{
		}

		// Token: 0x0600080D RID: 2061 RVA: 0x000214B0 File Offset: 0x0001F6B0
		protected CInteractionTransferProposal InteractionTransferProposal(Entity interactor)
		{
			return new CInteractionTransferProposal
			{
				RequireHeld = this.RequireHold,
				RequirePress = this.RequirePress,
				Interactor = interactor,
				AllowAct = (this.RequiredType == InteractionType.Act || this.AllowActOrGrab),
				AllowGrab = (this.RequiredType == InteractionType.Grab || this.AllowActOrGrab)
			};
		}

		// Token: 0x0600080E RID: 2062 RVA: 0x0002151C File Offset: 0x0001F71C
		protected Entity CreateProposal(Entity interactor, Entity item, Entity source, Entity destination, TransferFlags flags = TransferFlags.Null, int refuse_merge_with = 0)
		{
			Entity entity = TransferProposalSystem.CreateProposal(this.Context, this, item, source, destination, flags, refuse_merge_with);
			this.Context.Set<CInteractionTransferProposal>(entity, this.InteractionTransferProposal(interactor));
			return entity;
		}

		// Token: 0x0600080F RID: 2063
		public abstract void SendTransfer(Entity transfer, Entity acceptance, EntityContext ctx);

		// Token: 0x06000810 RID: 2064
		public abstract void ReceiveResult(Entity result, Entity transfer, Entity acceptance, EntityContext ctx);

		// Token: 0x06000811 RID: 2065
		public abstract void Tidy(EntityContext ctx, CItemTransferProposal proposal);

		// Token: 0x06000812 RID: 2066 RVA: 0x000034D0 File Offset: 0x000016D0
		protected override void Perform(ref InteractionData data)
		{
		}

		// Token: 0x06000814 RID: 2068 RVA: 0x000032C7 File Offset: 0x000014C7
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
