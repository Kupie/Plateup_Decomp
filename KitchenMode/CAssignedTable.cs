using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020003A6 RID: 934
	public struct CAssignedTable : IComponentData
	{
		// Token: 0x06000A19 RID: 2585 RVA: 0x00028ABE File Offset: 0x00026CBE
		public static implicit operator Entity(CAssignedTable h)
		{
			return h.Table;
		}

		// Token: 0x04000993 RID: 2451
		public Entity Table;
	}
}
