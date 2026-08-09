using System;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000523 RID: 1315
	public class StopCollisions : GenericObjectView
	{
		// Token: 0x06000F82 RID: 3970 RVA: 0x000417A5 File Offset: 0x0003F9A5
		public override void Initialise()
		{
			base.Initialise();
			Physics.IgnoreLayerCollision((int)Mathf.Log((float)this.Layer1.value, 2f), (int)Mathf.Log((float)this.Layer2.value, 2f), true);
		}

		// Token: 0x06000F83 RID: 3971 RVA: 0x000417E1 File Offset: 0x0003F9E1
		public override void Remove()
		{
			Physics.IgnoreLayerCollision((int)Mathf.Log((float)this.Layer1.value, 2f), (int)Mathf.Log((float)this.Layer2.value, 2f), false);
			base.Remove();
		}

		// Token: 0x04000D29 RID: 3369
		[Header("Configuration")]
		[SerializeField]
		private LayerMask Layer1;

		// Token: 0x04000D2A RID: 3370
		[SerializeField]
		private LayerMask Layer2;
	}
}
