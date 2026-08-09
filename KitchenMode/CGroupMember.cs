using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200037A RID: 890
	[InternalBufferCapacity(4)]
	public struct CGroupMember : IBufferElementData
	{
		// Token: 0x06000A12 RID: 2578 RVA: 0x000289F8 File Offset: 0x00026BF8
		public static implicit operator CGroupMember(Entity t)
		{
			return new CGroupMember
			{
				Customer = t
			};
		}

		// Token: 0x06000A13 RID: 2579 RVA: 0x00028A16 File Offset: 0x00026C16
		public static implicit operator Entity(CGroupMember h)
		{
			return h.Customer;
		}

		// Token: 0x04000964 RID: 2404
		public Entity Customer;
	}
}
