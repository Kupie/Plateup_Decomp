using System;
using Controllers;
using MessagePack;

namespace Kitchen
{
	// Token: 0x02000547 RID: 1351
	[AutoUnion]
	public interface ICommandUpdate
	{
		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x06001000 RID: 4096
		[Key(0)]
		SourceIdentifier SourceIdentifier { get; }
	}
}
