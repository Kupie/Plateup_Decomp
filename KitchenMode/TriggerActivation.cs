using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000286 RID: 646
	[UpdateBefore(typeof(ItemTransferGroup))]
	public class TriggerActivation : ItemInteractionSystem
	{
		// Token: 0x06000710 RID: 1808 RVA: 0x0001D3D7 File Offset: 0x0001B5D7
		protected override void Initialise()
		{
			base.Initialise();
			this.ClearActivations = base.GetEntityQuery(new ComponentType[] { typeof(CRequiresHeldActivation) });
		}

		// Token: 0x06000711 RID: 1809 RVA: 0x0001D408 File Offset: 0x0001B608
		protected override EntityContext CreateContext()
		{
			EntityContext entityContext = base.CreateContext();
			entityContext.Remove<CIsInactive>(this.ClearActivations);
			return entityContext;
		}

		// Token: 0x06000712 RID: 1810 RVA: 0x0001D42C File Offset: 0x0001B62C
		protected override bool IsPossible(ref InteractionData data)
		{
			if (base.Has<CPreventUse>(data.Target))
			{
				return false;
			}
			this.RequireHeld = base.Has<CRequiresHeldActivation>(data.Target);
			this.RequirePressed = base.Has<CRequiresActivation>(data.Target);
			CTakesDuration ctakesDuration;
			return (this.RequireHeld || this.RequirePressed) && (!base.HasComponent<CLockedWhileDuration>(data.Target) || !base.Require<CTakesDuration>(data.Target, out ctakesDuration) || !ctakesDuration.Active);
		}

		// Token: 0x06000713 RID: 1811 RVA: 0x0001D4A8 File Offset: 0x0001B6A8
		protected override void Perform(ref InteractionData data)
		{
			if (this.RequireHeld)
			{
				data.Context.Remove<CIsInactive>(data.Target);
			}
			if (this.RequirePressed)
			{
				if (base.HasComponent<CIsInactive>(data.Target))
				{
					data.Context.Remove<CIsInactive>(data.Target);
					return;
				}
				data.Context.Add<CIsInactive>(data.Target);
			}
		}

		// Token: 0x06000715 RID: 1813 RVA: 0x00015E26 File Offset: 0x00014026
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x0400063E RID: 1598
		private EntityQuery ClearActivations;

		// Token: 0x0400063F RID: 1599
		private bool RequireHeld;

		// Token: 0x04000640 RID: 1600
		private bool RequirePressed;
	}
}
