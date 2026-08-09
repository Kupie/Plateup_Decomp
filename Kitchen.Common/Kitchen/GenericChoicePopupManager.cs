using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020001B6 RID: 438
	public abstract class GenericChoicePopupManager : PopupManager
	{
		// Token: 0x060005AE RID: 1454
		protected abstract bool HandleDecision(Entity popup, GenericChoiceDecision decision);

		// Token: 0x060005AF RID: 1455 RVA: 0x00017130 File Offset: 0x00015330
		public override bool UpdatePopup(Entity popup)
		{
			CGenericChoicePopup cgenericChoicePopup;
			return !base.Require<CGenericChoicePopup>(popup, out cgenericChoicePopup) || (cgenericChoicePopup.Decision != GenericChoiceDecision.None && this.HandleDecision(popup, cgenericChoicePopup.Decision));
		}

		// Token: 0x060005B1 RID: 1457 RVA: 0x00017169 File Offset: 0x00015369
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
