using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000594 RID: 1428
	public struct CLinkedView : ISystemStateComponentData, IComponentData
	{
		// Token: 0x04000E66 RID: 3686
		public ViewIdentifier Identifier;

		// Token: 0x04000E67 RID: 3687
		public bool DoNotUpdate;
	}
}
