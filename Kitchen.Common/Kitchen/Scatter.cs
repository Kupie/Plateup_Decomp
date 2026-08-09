using System;
using System.Collections.Generic;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x0200051F RID: 1311
	public class Scatter : MonoBehaviour
	{
		// Token: 0x06000F79 RID: 3961 RVA: 0x00041534 File Offset: 0x0003F734
		private void Start()
		{
			int num = global::UnityEngine.Random.Range(this.Min, this.Max);
			for (int i = 0; i < num; i++)
			{
				Vector2 vector = global::UnityEngine.Random.insideUnitCircle * this.Distance;
				global::UnityEngine.Object.Instantiate<GameObject>(this.Children.Random<GameObject>(), base.transform.position + new Vector3(vector.x, 0f, vector.y), Quaternion.Euler(0f, (float)global::UnityEngine.Random.Range(0, 360), 0f), base.transform).transform.localScale = global::UnityEngine.Random.Range(0.75f, 1f) * Vector3.one;
			}
		}

		// Token: 0x04000D1A RID: 3354
		public GameObject PrimaryObject;

		// Token: 0x04000D1B RID: 3355
		public List<GameObject> Children;

		// Token: 0x04000D1C RID: 3356
		public int Min;

		// Token: 0x04000D1D RID: 3357
		public int Max = 5;

		// Token: 0x04000D1E RID: 3358
		public float Distance = 0.75f;
	}
}
