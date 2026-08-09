using System;
using Platforms;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x0200050C RID: 1292
	public class DemoSwitch : MonoBehaviour
	{
		// Token: 0x06000F2A RID: 3882 RVA: 0x00040498 File Offset: 0x0003E698
		private void Awake()
		{
			bool flag = (PlatformSettings.IsDemoMode ? this.ShowOnDemo : this.ShowOnNonDemo);
			this.Target.SetActive(flag);
		}

		// Token: 0x04000CD8 RID: 3288
		public bool ShowOnDemo;

		// Token: 0x04000CD9 RID: 3289
		public bool ShowOnNonDemo;

		// Token: 0x04000CDA RID: 3290
		public GameObject Target;
	}
}
