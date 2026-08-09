using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000570 RID: 1392
	public struct CHasAssociatedBubble : IComponentData
	{
		// Token: 0x06000FEB RID: 4075 RVA: 0x00043D7E File Offset: 0x00041F7E
		public static implicit operator Entity(CHasAssociatedBubble h)
		{
			return h.Entity;
		}

		// Token: 0x06000FEC RID: 4076 RVA: 0x00043D88 File Offset: 0x00041F88
		public static implicit operator CHasAssociatedBubble(Entity h)
		{
			return new CHasAssociatedBubble
			{
				Entity = h
			};
		}

		// Token: 0x04000F31 RID: 3889
		public Entity Entity;
	}
}
