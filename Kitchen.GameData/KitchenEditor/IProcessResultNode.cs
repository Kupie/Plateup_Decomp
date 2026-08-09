using System;

namespace KitchenEditor
{
	// Token: 0x02000009 RID: 9
	public interface IProcessResultNode : IGameDataReference
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x0600000A RID: 10
		ProcessConnection SourceProcesses { get; }
	}
}
