using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200058F RID: 1423
	[Serializable]
	public struct CEventIndicatorRequest : IComponentData
	{
		// Token: 0x04000F71 RID: 3953
		public EventType Event;
	}
}
