using System;
using TMPro;
using UnityEngine;

namespace Kitchen.Modules
{
	// Token: 0x02000613 RID: 1555
	public class PromptedButtonModule : InputPromptElement
	{
		// Token: 0x06001313 RID: 4883 RVA: 0x0004E5CB File Offset: 0x0004C7CB
		public void SetLabel(string msg)
		{
			this.TextLabel.text = msg;
		}

		// Token: 0x06001314 RID: 4884 RVA: 0x0004E5DC File Offset: 0x0004C7DC
		public void AddConsent()
		{
			this.Consent = ModuleDirectory.Add<ConsentElement>(base.transform.parent, default(Vector2));
			this.Consent.transform.localPosition = base.transform.localPosition - Vector3.up * 0.5f;
		}

		// Token: 0x04001032 RID: 4146
		[SerializeField]
		private TextMeshPro TextLabel;

		// Token: 0x04001033 RID: 4147
		public ConsentElement Consent;
	}
}
