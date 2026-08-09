using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020001C9 RID: 457
	[InternalBufferCapacity(4)]
	public struct CAttachments : IBufferElementData
	{
		// Token: 0x060004BB RID: 1211 RVA: 0x00014436 File Offset: 0x00012636
		public static implicit operator Entity(CAttachments a)
		{
			return a.Entity;
		}

		// Token: 0x060004BC RID: 1212 RVA: 0x00014440 File Offset: 0x00012640
		public static implicit operator CAttachments(Entity a)
		{
			return new CAttachments
			{
				Entity = a
			};
		}

		// Token: 0x04000427 RID: 1063
		public Entity Entity;
	}
}
