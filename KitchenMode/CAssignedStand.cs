using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020003A7 RID: 935
	public struct CAssignedStand : IComponentData
	{
		// Token: 0x06000A1A RID: 2586 RVA: 0x00028AC6 File Offset: 0x00026CC6
		public static implicit operator Entity(CAssignedStand h)
		{
			return h.Stand;
		}

		// Token: 0x04000994 RID: 2452
		public Entity Stand;
	}
}
