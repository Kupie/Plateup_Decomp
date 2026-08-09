using System;
using System.Threading.Tasks;
using Platforms;

namespace Kitchen.NetworkSupport
{
	// Token: 0x02000014 RID: 20
	public interface INetworkService
	{
		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000065 RID: 101
		PlatformState State { get; }

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000066 RID: 102
		// (set) Token: 0x06000067 RID: 103
		bool ShouldConnect { get; set; }

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000068 RID: 104
		string Name { get; }

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000069 RID: 105
		bool IsCrossplay { get; }

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x0600006A RID: 106
		bool CanAcceptJoinCode { get; }

		// Token: 0x0600006B RID: 107
		Task<Result<INetworkTarget>> GetTargetFromJoinCode(JoinCode invite);

		// Token: 0x0600006C RID: 108
		bool CanHandleTarget(INetworkTarget target);

		// Token: 0x0600006D RID: 109
		INetworkTransport GetNewTransport(JoinCode join_code);

		// Token: 0x0600006E RID: 110
		Task<Result<INetworkTarget>> CanHandleInvite(NetworkInviteData data);
	}
}
