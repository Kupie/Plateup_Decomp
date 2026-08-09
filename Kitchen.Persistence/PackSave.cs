using System;
using System.Collections.Generic;
using MessagePack;

namespace Kitchen
{
	// Token: 0x0200000D RID: 13
	[MessagePackObject(false)]
	public struct PackSave
	{
		// Token: 0x04000013 RID: 19
		[Key(0)]
		public int SaveVersion;

		// Token: 0x04000014 RID: 20
		[Key(1)]
		public List<ISaveObject> SaveObjects;
	}
}
