using System;
using System.Collections.Generic;
using UnityEngine;

namespace Kitchen.Components
{
	// Token: 0x020005CD RID: 1485
	public class AnimationSoundSource : SoundSource
	{
		// Token: 0x060011B9 RID: 4537 RVA: 0x0004953C File Offset: 0x0004773C
		public void Play(int id)
		{
			if (id >= 0 && id < this.SoundList.Count)
			{
				AudioClip audioClip = this.SoundList[id];
				base.Configure(SoundCategory.Effects, audioClip);
				this.ShouldLoop = false;
				base.Play();
			}
		}

		// Token: 0x04000F00 RID: 3840
		public List<AudioClip> SoundList = new List<AudioClip>();
	}
}
