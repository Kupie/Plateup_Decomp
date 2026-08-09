using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200010D RID: 269
	public struct CIsInteractor : IComponentData
	{
		// Token: 0x040002AA RID: 682
		public float InteractionOffset;

		// Token: 0x040002AB RID: 683
		public float InteractionRadius;

		// Token: 0x040002AC RID: 684
		public InteractionMode Mode;
	}
}
