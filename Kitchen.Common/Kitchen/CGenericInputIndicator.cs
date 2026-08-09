using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200019D RID: 413
	public struct CGenericInputIndicator : IComponentData
	{
		// Token: 0x0400048E RID: 1166
		public InputIndicatorMessage Message;

		// Token: 0x0400048F RID: 1167
		public int CreateForPlayer;
	}
}
