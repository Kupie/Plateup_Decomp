using System;
using System.Collections.Generic;
using Sirenix.Serialization;
using UnityEngine;

namespace KitchenData
{
	// Token: 0x020000F9 RID: 249
	public struct AudioAssetRandom : IAudioAsset
	{
		// Token: 0x1700009A RID: 154
		// (get) Token: 0x06000291 RID: 657 RVA: 0x0000AF7A File Offset: 0x0000917A
		public AudioClip GetClip
		{
			get
			{
				return this.Clips[global::UnityEngine.Random.Range(0, this.Clips.Count)];
			}
		}

		// Token: 0x040004B8 RID: 1208
		[OdinSerialize]
		private List<AudioClip> Clips;
	}
}
