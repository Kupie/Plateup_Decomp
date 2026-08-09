using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000105 RID: 261
	public class EndOfDemoPopup : GenericChoicePopupManager
	{
		// Token: 0x17000007 RID: 7
		// (get) Token: 0x0600037B RID: 891 RVA: 0x0000F55C File Offset: 0x0000D75C
		public override PopupType ManagedType
		{
			get
			{
				return PopupType.EndDemoPopup;
			}
		}

		// Token: 0x0600037C RID: 892 RVA: 0x0000F560 File Offset: 0x0000D760
		protected override bool HandleDecision(Entity popup, GenericChoiceDecision decision)
		{
			return true;
		}

		// Token: 0x0600037D RID: 893 RVA: 0x0000F563 File Offset: 0x0000D763
		public override Entity CreateNewPopup(Entity request)
		{
			return base.PopupUtilities.CreateGenericPopup(GenericChoiceType.OnlyAccept, this.ManagedType, PopupLocation.Centre);
		}

		// Token: 0x0600037F RID: 895 RVA: 0x0000F584 File Offset: 0x0000D784
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
