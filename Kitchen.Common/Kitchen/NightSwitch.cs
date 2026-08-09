using System;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000519 RID: 1305
	public class NightSwitch : MonoBehaviour
	{
		// Token: 0x06000F65 RID: 3941 RVA: 0x000411AC File Offset: 0x0003F3AC
		private void Update()
		{
			bool flag = Shader.GetGlobalFloat(NightSwitch.Fade) > 0.8f;
			if (!this.IsUpdated || this.IsNight != flag)
			{
				this.IsUpdated = true;
				this.SetNight(flag);
				this.IsNight = flag;
			}
		}

		// Token: 0x06000F66 RID: 3942 RVA: 0x000411F1 File Offset: 0x0003F3F1
		public void SetNight(bool is_night)
		{
			if (this.Day != null)
			{
				this.Day.SetActive(!is_night);
			}
			if (this.Night != null)
			{
				this.Night.SetActive(is_night);
			}
		}

		// Token: 0x04000D09 RID: 3337
		public GameObject Day;

		// Token: 0x04000D0A RID: 3338
		public GameObject Night;

		// Token: 0x04000D0B RID: 3339
		private static readonly int Fade = Shader.PropertyToID("_NightFade");

		// Token: 0x04000D0C RID: 3340
		private bool IsNight;

		// Token: 0x04000D0D RID: 3341
		private bool IsUpdated;
	}
}
