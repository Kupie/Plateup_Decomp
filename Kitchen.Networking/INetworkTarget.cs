using System;

namespace Kitchen
{
	// Token: 0x02000004 RID: 4
	public interface INetworkTarget : IEquatable<INetworkTarget>, IPlatformSpecificIdentifier, IEquatable<IPlatformSpecificIdentifier>
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000003 RID: 3
		bool IsHostMode { get; }

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000004 RID: 4
		bool IsValid { get; }

		// Token: 0x06000005 RID: 5
		bool IsEquivalent(INetworkTarget other);
	}
}
