using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200058B RID: 1419
	[Serializable]
	public struct CTableSetIndicator : IComponentData
	{
		// Token: 0x04000F67 RID: 3943
		public int Count;

		// Token: 0x04000F68 RID: 3944
		public DecorationValues Decoration;

		// Token: 0x04000F69 RID: 3945
		public bool InteractionTarget;
	}
}
