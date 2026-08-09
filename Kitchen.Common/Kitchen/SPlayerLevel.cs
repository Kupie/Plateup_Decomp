using System;
using MessagePack;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000453 RID: 1107
	[MessagePackObject(false)]
	[Serializable]
	public struct SPlayerLevel : IComponentData
	{
		// Token: 0x04000B87 RID: 2951
		[Key(0)]
		public int Level;

		// Token: 0x04000B88 RID: 2952
		[Key(1)]
		public int ExpProgress;
	}
}
