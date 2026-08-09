using System;
using System.Collections.Generic;
using KitchenData;
using UnityEngine;

namespace Kitchen.Components
{
	// Token: 0x020005D1 RID: 1489
	[Serializable]
	public struct MusicTrackSet
	{
		// Token: 0x04000F0C RID: 3852
		public Season Season;

		// Token: 0x04000F0D RID: 3853
		public RestaurantSetting Setting;

		// Token: 0x04000F0E RID: 3854
		public bool IsMenuTrack;

		// Token: 0x04000F0F RID: 3855
		public AudioClip Intro;

		// Token: 0x04000F10 RID: 3856
		public AudioClip Outro;

		// Token: 0x04000F11 RID: 3857
		public List<AudioClip> Loops;
	}
}
