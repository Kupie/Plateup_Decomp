using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000108 RID: 264
	public class SpeedrunCompletedPopup : GenericChoicePopupManager
	{
		// Token: 0x1700000A RID: 10
		// (get) Token: 0x0600038A RID: 906 RVA: 0x0000F5D7 File Offset: 0x0000D7D7
		public override PopupType ManagedType
		{
			get
			{
				return PopupType.SpeedrunCompleted;
			}
		}

		// Token: 0x0600038B RID: 907 RVA: 0x0000F560 File Offset: 0x0000D760
		protected override bool HandleDecision(Entity popup, GenericChoiceDecision decision)
		{
			return true;
		}

		// Token: 0x0600038C RID: 908 RVA: 0x0000F5DC File Offset: 0x0000D7DC
		public override Entity CreateNewPopup(Entity request)
		{
			Entity entity = base.PopupUtilities.CreateGenericPopup(GenericChoiceType.OnlyAccept, this.ManagedType, PopupLocation.Centre);
			base.CopyData<CPopupSpeedrunCompleted>(request, entity);
			return entity;
		}

		// Token: 0x0600038E RID: 910 RVA: 0x0000F584 File Offset: 0x0000D784
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
