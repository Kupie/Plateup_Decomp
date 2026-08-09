using System;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x0200051E RID: 1310
	public class Scale : MonoBehaviour
	{
		// Token: 0x06000F77 RID: 3959 RVA: 0x000414EC File Offset: 0x0003F6EC
		private void Start()
		{
			base.transform.localScale = Vector3.one * global::UnityEngine.Random.Range(this.Min, this.Max);
		}

		// Token: 0x04000D18 RID: 3352
		public float Min = 0.75f;

		// Token: 0x04000D19 RID: 3353
		public float Max = 1.25f;
	}
}
