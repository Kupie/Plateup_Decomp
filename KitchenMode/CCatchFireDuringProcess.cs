using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000087 RID: 135
	public struct CCatchFireDuringProcess : IApplianceProperty, IAttachableProperty, IComponentData
	{
		// Token: 0x040000FB RID: 251
		public int Process;

		// Token: 0x040000FC RID: 252
		public float Probability;

		// Token: 0x040000FD RID: 253
		public float BadProbability;
	}
}
