using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200036A RID: 874
	public struct CTableSet : IComponentData
	{
		// Token: 0x04000943 RID: 2371
		public bool IsWaitingTable;

		// Token: 0x04000944 RID: 2372
		public int ChairCount;
	}
}
