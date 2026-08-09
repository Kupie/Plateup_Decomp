using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200018E RID: 398
	public class QuitToLobbyPopup : GenericChoicePopupManager
	{
		// Token: 0x17000048 RID: 72
		// (get) Token: 0x0600053D RID: 1341 RVA: 0x00015BF4 File Offset: 0x00013DF4
		public override PopupType ManagedType
		{
			get
			{
				return PopupType.QuitToLobby;
			}
		}

		// Token: 0x0600053E RID: 1342 RVA: 0x00015BF8 File Offset: 0x00013DF8
		protected override bool HandleDecision(Entity popup, GenericChoiceDecision decision)
		{
			if (decision == GenericChoiceDecision.Accept)
			{
				base.StartSceneTransition(SceneType.Franchise);
			}
			return true;
		}

		// Token: 0x0600053F RID: 1343 RVA: 0x00015AEE File Offset: 0x00013CEE
		public override Entity CreateNewPopup(Entity request)
		{
			return base.PopupUtilities.CreateGenericPopup(GenericChoiceType.AcceptOrCancel, this.ManagedType, PopupLocation.Centre);
		}

		// Token: 0x06000541 RID: 1345 RVA: 0x00015B0F File Offset: 0x00013D0F
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
