using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200018B RID: 395
	public class AbandonRestaurantPopup : GenericChoicePopupManager
	{
		// Token: 0x17000045 RID: 69
		// (get) Token: 0x0600052E RID: 1326 RVA: 0x0000E0F0 File Offset: 0x0000C2F0
		public override PopupType ManagedType
		{
			get
			{
				return PopupType.AbandonRestaurant;
			}
		}

		// Token: 0x0600052F RID: 1327 RVA: 0x00015ADB File Offset: 0x00013CDB
		protected override bool HandleDecision(Entity popup, GenericChoiceDecision decision)
		{
			if (decision == GenericChoiceDecision.Accept)
			{
				base.World.Add<CRequestQuitEvent>();
			}
			return true;
		}

		// Token: 0x06000530 RID: 1328 RVA: 0x00015AEE File Offset: 0x00013CEE
		public override Entity CreateNewPopup(Entity request)
		{
			return base.PopupUtilities.CreateGenericPopup(GenericChoiceType.AcceptOrCancel, this.ManagedType, PopupLocation.Centre);
		}

		// Token: 0x06000532 RID: 1330 RVA: 0x00015B0F File Offset: 0x00013D0F
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
