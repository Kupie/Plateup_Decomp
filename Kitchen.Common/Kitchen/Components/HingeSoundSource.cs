using System;
using UnityEngine;

namespace Kitchen.Components
{
	// Token: 0x020005CF RID: 1487
	public class HingeSoundSource : BaseSoundSource
	{
		// Token: 0x060011BD RID: 4541 RVA: 0x0004964C File Offset: 0x0004784C
		private void Update()
		{
			this.Lifetime += Time.deltaTime;
			if (this.Lifetime < 5f)
			{
				return;
			}
			float num = Mathf.Clamp((Mathf.Abs(this.Joint.velocity) - this.MinimumVelocity) / 90f, 0f, 1f);
			this.Volume = num * this.VolumeVariation;
			this.SetVolume();
		}

		// Token: 0x04000F04 RID: 3844
		public HingeJoint Joint;

		// Token: 0x04000F05 RID: 3845
		public float BasePitch = 1f;

		// Token: 0x04000F06 RID: 3846
		public float PitchVariation = 0.5f;

		// Token: 0x04000F07 RID: 3847
		public float VolumeVariation = 0.5f;

		// Token: 0x04000F08 RID: 3848
		public float MinimumVelocity = 20f;

		// Token: 0x04000F09 RID: 3849
		public float Lifetime;
	}
}
