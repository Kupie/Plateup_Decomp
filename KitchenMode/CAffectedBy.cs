using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020001C6 RID: 454
	[InternalBufferCapacity(4)]
	public struct CAffectedBy : IBufferElementData
	{
		// Token: 0x060004B9 RID: 1209 RVA: 0x0001440E File Offset: 0x0001260E
		public static implicit operator Entity(CAffectedBy a)
		{
			return a.Entity;
		}

		// Token: 0x060004BA RID: 1210 RVA: 0x00014418 File Offset: 0x00012618
		public static implicit operator CAffectedBy(Entity a)
		{
			return new CAffectedBy
			{
				Entity = a
			};
		}

		// Token: 0x04000424 RID: 1060
		public Entity Entity;

		// Token: 0x020001C7 RID: 455
		public struct Marker : IComponentData
		{
		}
	}
}
