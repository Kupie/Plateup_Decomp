using System;
using Controllers;
using MessagePack;

namespace Kitchen
{
	// Token: 0x02000548 RID: 1352
	[MessagePackObject(false)]
	[Serializable]
	public struct ControlCommand : ICommandUpdate
	{
		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x06001001 RID: 4097 RVA: 0x00042CEE File Offset: 0x00040EEE
		// (set) Token: 0x06001002 RID: 4098 RVA: 0x00042CF6 File Offset: 0x00040EF6
		[Key(0)]
		public SourceIdentifier SourceIdentifier { readonly get; set; }

		// Token: 0x04000D8B RID: 3467
		[Key(1)]
		public CommandType Type;

		// Token: 0x04000D8C RID: 3468
		[Key(2)]
		public ICommandData Data;
	}
}
