using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020003A8 RID: 936
	public struct CAssignedMenu : IComponentData
	{
		// Token: 0x06000A1B RID: 2587 RVA: 0x00028ACE File Offset: 0x00026CCE
		public static implicit operator Entity(CAssignedMenu h)
		{
			return h.Menu;
		}

		// Token: 0x04000995 RID: 2453
		public Entity Menu;
	}
}
