using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200018D RID: 397
	public class LeaveTutorialPopup : GenericChoicePopupManager
	{
		// Token: 0x17000047 RID: 71
		// (get) Token: 0x06000538 RID: 1336 RVA: 0x00015BF0 File Offset: 0x00013DF0
		public override PopupType ManagedType
		{
			get
			{
				return PopupType.LeaveTutorial;
			}
		}

		// Token: 0x06000539 RID: 1337 RVA: 0x00015ADB File Offset: 0x00013CDB
		protected override bool HandleDecision(Entity popup, GenericChoiceDecision decision)
		{
			if (decision == GenericChoiceDecision.Accept)
			{
				base.World.Add<CRequestQuitEvent>();
			}
			return true;
		}

		// Token: 0x0600053A RID: 1338 RVA: 0x00015AEE File Offset: 0x00013CEE
		public override Entity CreateNewPopup(Entity request)
		{
			return base.PopupUtilities.CreateGenericPopup(GenericChoiceType.AcceptOrCancel, this.ManagedType, PopupLocation.Centre);
		}

		// Token: 0x0600053C RID: 1340 RVA: 0x00015B0F File Offset: 0x00013D0F
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
