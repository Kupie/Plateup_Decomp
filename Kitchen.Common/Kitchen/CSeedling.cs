using System;
using MessagePack;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000440 RID: 1088
	[MessagePackObject(false)]
	public struct CSeedling : IPackSaved, IComponentData
	{
		// Token: 0x04000B7C RID: 2940
		[Key(0)]
		public int Stage;

		// Token: 0x04000B7D RID: 2941
		[Key(1)]
		public bool HasCompost;
	}
}
