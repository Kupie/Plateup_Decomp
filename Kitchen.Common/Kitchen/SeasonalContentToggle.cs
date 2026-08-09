using System;
using KitchenData;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000520 RID: 1312
	public class SeasonalContentToggle : MonoBehaviour
	{
		// Token: 0x06000F7B RID: 3963 RVA: 0x0004160C File Offset: 0x0003F80C
		private void Awake()
		{
			if (this.Target == null)
			{
				return;
			}
			Season season = Seasons.GetSeason();
			this.Target.SetActive(this.SeasonActive == season);
		}

		// Token: 0x04000D1F RID: 3359
		public Season SeasonActive;

		// Token: 0x04000D20 RID: 3360
		public GameObject Target;
	}
}
