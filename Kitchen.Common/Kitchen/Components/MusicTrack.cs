using System;
using System.Collections.Generic;
using KitchenData;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Kitchen.Components
{
	// Token: 0x020005D6 RID: 1494
	[CreateAssetMenu(fileName = "Music Track", menuName = "Kitchen/Music Track")]
	public class MusicTrack : SerializedScriptableObject
	{
		// Token: 0x04000F27 RID: 3879
		public Season Season;

		// Token: 0x04000F28 RID: 3880
		public List<RestaurantSetting> Settings;

		// Token: 0x04000F29 RID: 3881
		public bool IsMenuTrack;

		// Token: 0x04000F2A RID: 3882
		public bool IsGameplayTrack = true;

		// Token: 0x04000F2B RID: 3883
		public AudioClip Intro;

		// Token: 0x04000F2C RID: 3884
		public AudioClip Outro;

		// Token: 0x04000F2D RID: 3885
		public List<AudioClip> Loops;
	}
}
