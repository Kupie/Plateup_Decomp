using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000106 RID: 262
	public class PracticeBlockedPopup : GenericChoicePopupManager
	{
		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000380 RID: 896 RVA: 0x0000F58C File Offset: 0x0000D78C
		public override PopupType ManagedType
		{
			get
			{
				return PopupType.PracticeBlockedByParcelOrHolding;
			}
		}

		// Token: 0x06000381 RID: 897 RVA: 0x0000F58F File Offset: 0x0000D78F
		public override Entity CreateNewPopup(Entity request)
		{
			return base.PopupUtilities.CreateGenericPopup(GenericChoiceType.AcceptOrCancel, PopupType.PracticeBlockedByParcelOrHolding, PopupLocation.Centre);
		}

		// Token: 0x06000382 RID: 898 RVA: 0x0000F560 File Offset: 0x0000D760
		protected override bool HandleDecision(Entity popup, GenericChoiceDecision decision)
		{
			return true;
		}

		// Token: 0x06000384 RID: 900 RVA: 0x0000F584 File Offset: 0x0000D784
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
