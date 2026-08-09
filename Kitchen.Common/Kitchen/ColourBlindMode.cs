using System;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x0200050A RID: 1290
	public class ColourBlindMode : MonoBehaviour
	{
		// Token: 0x06000F26 RID: 3878 RVA: 0x000403C8 File Offset: 0x0003E5C8
		private void Update()
		{
			bool flag = (Preferences.Get<bool>(Pref.AccessibilityColourBlindMode) ? this.ShowInColourblindMode : this.ShowInNonColourblindMode);
			if (this.Element.activeSelf != flag)
			{
				this.Element.SetActive(flag);
			}
		}

		// Token: 0x04000CD4 RID: 3284
		public bool ShowInColourblindMode = true;

		// Token: 0x04000CD5 RID: 3285
		public bool ShowInNonColourblindMode;

		// Token: 0x04000CD6 RID: 3286
		public GameObject Element;
	}
}
