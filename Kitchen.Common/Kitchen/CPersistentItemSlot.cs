using System;
using MessagePack;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020003A4 RID: 932
	[MessagePackObject(false)]
	public struct CPersistentItemSlot : IPackSaved, IComponentData
	{
		// Token: 0x04000977 RID: 2423
		[Key(0)]
		public int SlotID;
	}
}
