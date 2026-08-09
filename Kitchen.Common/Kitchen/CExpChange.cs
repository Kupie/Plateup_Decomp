using System;
using MessagePack;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000454 RID: 1108
	[MessagePackObject(false)]
	[Serializable]
	public struct CExpChange : IComponentData
	{
		// Token: 0x04000B89 RID: 2953
		[Key(0)]
		public SPlayerLevel Old;

		// Token: 0x04000B8A RID: 2954
		[Key(1)]
		public SPlayerLevel New;

		// Token: 0x04000B8B RID: 2955
		[Key(2)]
		public int ExpGranted;

		// Token: 0x04000B8C RID: 2956
		[Key(3)]
		public int ExpIdentifier;
	}
}
