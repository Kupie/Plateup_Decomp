using System;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000514 RID: 1300
	public class Jitter : MonoBehaviour
	{
		// Token: 0x06000F4F RID: 3919 RVA: 0x00040BA4 File Offset: 0x0003EDA4
		private void Start()
		{
			Vector2 vector = global::UnityEngine.Random.insideUnitCircle * this.Distance;
			base.transform.localPosition += new Vector3(vector.x, 0f, vector.y);
		}

		// Token: 0x04000CF6 RID: 3318
		public float Distance = 0.1f;
	}
}
