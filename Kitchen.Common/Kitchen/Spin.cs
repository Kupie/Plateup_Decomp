using System;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000521 RID: 1313
	public class Spin : MonoBehaviour
	{
		// Token: 0x06000F7D RID: 3965 RVA: 0x00041642 File Offset: 0x0003F842
		private void Start()
		{
			this.Rotation = (float)global::UnityEngine.Random.Range(0, 360);
			base.transform.localRotation = Quaternion.AngleAxis(this.Rotation, Vector3.up);
		}

		// Token: 0x06000F7E RID: 3966 RVA: 0x00041674 File Offset: 0x0003F874
		protected virtual void Update()
		{
			if (this.SpinDuringGameplay)
			{
				base.transform.localRotation = Quaternion.AngleAxis(this.Rotation += this.SpinRate * Time.deltaTime, Vector3.up);
			}
		}

		// Token: 0x04000D21 RID: 3361
		public bool SpinDuringGameplay;

		// Token: 0x04000D22 RID: 3362
		public float SpinRate;

		// Token: 0x04000D23 RID: 3363
		protected float Rotation;
	}
}
