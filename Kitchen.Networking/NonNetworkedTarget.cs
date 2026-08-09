using System;

namespace Kitchen
{
	// Token: 0x02000005 RID: 5
	public struct NonNetworkedTarget : INetworkTarget, IEquatable<INetworkTarget>, IPlatformSpecificIdentifier, IEquatable<IPlatformSpecificIdentifier>
	{
		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000006 RID: 6 RVA: 0x00002050 File Offset: 0x00000250
		public static NonNetworkedTarget Host
		{
			get
			{
				return default(NonNetworkedTarget);
			}
		}

		// Token: 0x06000007 RID: 7 RVA: 0x00002066 File Offset: 0x00000266
		public bool Equals(INetworkTarget other)
		{
			return other is NonNetworkedTarget;
		}

		// Token: 0x06000008 RID: 8 RVA: 0x00002066 File Offset: 0x00000266
		public bool Equals(IPlatformSpecificIdentifier other)
		{
			return other is NonNetworkedTarget;
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000009 RID: 9 RVA: 0x00002071 File Offset: 0x00000271
		public bool IsHostMode
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x0600000A RID: 10 RVA: 0x00002071 File Offset: 0x00000271
		public bool IsValid
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0600000B RID: 11 RVA: 0x00002074 File Offset: 0x00000274
		public bool IsEquivalent(INetworkTarget other)
		{
			return this.Equals(other);
		}
	}
}
