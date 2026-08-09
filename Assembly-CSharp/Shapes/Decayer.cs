using System;
using UnityEngine;

namespace Shapes
{
	// Token: 0x0200001D RID: 29
	[Serializable]
	public class Decayer
	{
		// Token: 0x060000BA RID: 186 RVA: 0x000056C2 File Offset: 0x000038C2
		public void SetT(float v)
		{
			this.t = v;
		}

		// Token: 0x060000BB RID: 187 RVA: 0x000056CC File Offset: 0x000038CC
		public void Update()
		{
			this.t = Mathf.Max(0f, this.t - this.decaySpeed * Time.deltaTime);
			float num = ((this.curve.keys.Length != 0) ? this.curve.Evaluate(1f - this.t) : this.t);
			this.value = num * this.magnitude;
			this.valueInv = (1f - num) * this.magnitude;
		}

		// Token: 0x040000F8 RID: 248
		public float decaySpeed;

		// Token: 0x040000F9 RID: 249
		public float magnitude;

		// Token: 0x040000FA RID: 250
		public AnimationCurve curve;

		// Token: 0x040000FB RID: 251
		[NonSerialized]
		public float value;

		// Token: 0x040000FC RID: 252
		[NonSerialized]
		public float valueInv;

		// Token: 0x040000FD RID: 253
		[NonSerialized]
		public float t;
	}
}
