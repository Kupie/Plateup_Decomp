using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020003AB RID: 939
	public struct COccupiedByGroup : IComponentData
	{
		// Token: 0x06000A1C RID: 2588 RVA: 0x00028AD6 File Offset: 0x00026CD6
		public static implicit operator Entity(COccupiedByGroup h)
		{
			return h.Group;
		}

		// Token: 0x04000998 RID: 2456
		public Entity Group;
	}
}
