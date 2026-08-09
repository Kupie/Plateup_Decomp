using System;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000022 RID: 34
	public class TutorialSpawnCustomer : TutorialAction
	{
		// Token: 0x0600007C RID: 124 RVA: 0x000055EF File Offset: 0x000037EF
		public TutorialSpawnCustomer(Vector3 pos, int count, bool order_sides = false, bool low_patience = false)
		{
			this.Position = pos;
			this.Count = count;
			this.OrderSides = order_sides;
			this.LowPatience = low_patience;
		}

		// Token: 0x04000042 RID: 66
		public Vector3 Position;

		// Token: 0x04000043 RID: 67
		public int Count;

		// Token: 0x04000044 RID: 68
		public bool OrderSides;

		// Token: 0x04000045 RID: 69
		public bool LowPatience;
	}
}
