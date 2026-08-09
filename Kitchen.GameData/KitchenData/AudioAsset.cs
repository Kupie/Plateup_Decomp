using System;
using Sirenix.Serialization;
using UnityEngine;

namespace KitchenData
{
	// Token: 0x020000F8 RID: 248
	public struct AudioAsset : IAudioAsset
	{
		// Token: 0x17000099 RID: 153
		// (get) Token: 0x06000290 RID: 656 RVA: 0x0000AF72 File Offset: 0x00009172
		public AudioClip GetClip
		{
			get
			{
				return this.Clip;
			}
		}

		// Token: 0x040004B7 RID: 1207
		[OdinSerialize]
		private AudioClip Clip;
	}
}
