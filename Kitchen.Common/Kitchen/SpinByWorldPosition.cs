using System;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000522 RID: 1314
	public class SpinByWorldPosition : Spin
	{
		// Token: 0x06000F80 RID: 3968 RVA: 0x000416BC File Offset: 0x0003F8BC
		protected override void Update()
		{
			Vector3 vector = base.transform.position - this.LastUpdatePosition;
			this.LastUpdatePosition = base.transform.position;
			if (vector.sqrMagnitude > this.MaxDistancePerSecond * Time.deltaTime)
			{
				this.Speed += this.GrowRate * Time.deltaTime;
			}
			else
			{
				this.Speed -= this.DecayRate * Time.deltaTime;
			}
			this.Speed = Mathf.Clamp(this.Speed, 0f, 2f);
			float spinRate = this.SpinRate;
			this.SpinRate *= this.Speed;
			base.Update();
			this.SpinRate = spinRate;
		}

		// Token: 0x04000D24 RID: 3364
		public float MaxDistancePerSecond = 0.1f;

		// Token: 0x04000D25 RID: 3365
		public float GrowRate = 0.1f;

		// Token: 0x04000D26 RID: 3366
		public float DecayRate = 0.05f;

		// Token: 0x04000D27 RID: 3367
		private Vector3 LastUpdatePosition;

		// Token: 0x04000D28 RID: 3368
		private float Speed;
	}
}
