using System;
using UnityEngine;

namespace Kitchen.Components
{
	// Token: 0x020005CE RID: 1486
	public class CollisionSoundSource : BaseSoundSource
	{
		// Token: 0x060011BB RID: 4539 RVA: 0x00049590 File Offset: 0x00047790
		private void OnCollisionEnter(Collision other)
		{
			if (this.StartTime == 0f)
			{
				this.StartTime = Time.realtimeSinceStartup;
			}
			if (Time.realtimeSinceStartup < this.StartTime + 5f)
			{
				return;
			}
			if (this.Layers != (this.Layers | (1 << other.gameObject.layer)))
			{
				return;
			}
			this.Volume = Mathf.Clamp((Mathf.Abs(other.relativeVelocity.magnitude) - this.MinimumVelocity) / 2f, 0f, 1f);
			this.SetVolume();
			this.Audio.Play();
		}

		// Token: 0x04000F01 RID: 3841
		public float MinimumVelocity = 1f;

		// Token: 0x04000F02 RID: 3842
		public LayerMask Layers;

		// Token: 0x04000F03 RID: 3843
		public float StartTime;
	}
}
