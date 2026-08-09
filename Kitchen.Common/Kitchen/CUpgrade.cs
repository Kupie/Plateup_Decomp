using System;
using MessagePack;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000447 RID: 1095
	[MessagePackObject(false)]
	public struct CUpgrade : IPackSaved, IComponentData
	{
		// Token: 0x04000B7F RID: 2943
		[Key(0)]
		public int ID;

		// Token: 0x04000B80 RID: 2944
		[Key(1)]
		public bool IsFromLevel;
	}
}
