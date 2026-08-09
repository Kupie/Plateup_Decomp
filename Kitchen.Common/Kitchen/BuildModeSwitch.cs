using System;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000509 RID: 1289
	public class BuildModeSwitch : MonoBehaviour
	{
		// Token: 0x06000F23 RID: 3875 RVA: 0x00040354 File Offset: 0x0003E554
		private void Update()
		{
			bool isPreparationTime = GameInfo.IsPreparationTime;
			if (!this.IsUpdated || this.IsPrepTime != isPreparationTime)
			{
				this.SetPrepTime(isPreparationTime);
				this.IsPrepTime = isPreparationTime;
				this.IsUpdated = true;
			}
		}

		// Token: 0x06000F24 RID: 3876 RVA: 0x0004038D File Offset: 0x0003E58D
		public void SetPrepTime(bool is_prep_time)
		{
			if (this.ItemMode != null)
			{
				this.ItemMode.SetActive(!is_prep_time);
			}
			if (this.ApplianceMode != null)
			{
				this.ApplianceMode.SetActive(is_prep_time);
			}
		}

		// Token: 0x04000CD0 RID: 3280
		public GameObject ItemMode;

		// Token: 0x04000CD1 RID: 3281
		public GameObject ApplianceMode;

		// Token: 0x04000CD2 RID: 3282
		private bool IsPrepTime;

		// Token: 0x04000CD3 RID: 3283
		private bool IsUpdated;
	}
}
