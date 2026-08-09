using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000051 RID: 81
	[UpdateInGroup(typeof(InteractionGroup))]
	public class ActivateSaveReload : InteractionSystem
	{
		// Token: 0x0600005C RID: 92 RVA: 0x000032CF File Offset: 0x000014CF
		protected override bool IsPossible(ref InteractionData data)
		{
			if (!base.Require<CLocationChoice>(data.Target, out this.Choice))
			{
				return false;
			}
			this.Entity = data.Target;
			return true;
		}

		// Token: 0x0600005D RID: 93 RVA: 0x000032F4 File Offset: 0x000014F4
		protected override void Perform(ref InteractionData data)
		{
			switch (this.Choice.State)
			{
			case SaveState.Empty:
				base.Set<SSelectedLocation>(new SSelectedLocation
				{
					Valid = true,
					Selected = this.Choice
				});
				return;
			case SaveState.Loaded:
			{
				Entity entity = base.PopupUtilities.RequestManagedPopup(PopupType.LoadPreviousSave);
				base.Set<CLocationPopupRequest>(entity, new CLocationPopupRequest
				{
					Location = this.Choice
				});
				return;
			}
			case SaveState.Failed:
			{
				Entity entity = base.PopupUtilities.RequestManagedPopup(PopupType.AbandonSave);
				base.Set<CLocationPopupRequest>(entity, new CLocationPopupRequest
				{
					Location = this.Choice
				});
				return;
			}
			default:
				return;
			}
		}

		// Token: 0x0600005F RID: 95 RVA: 0x000032C7 File Offset: 0x000014C7
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x04000063 RID: 99
		private Entity Entity;

		// Token: 0x04000064 RID: 100
		private CLocationChoice Choice;
	}
}
