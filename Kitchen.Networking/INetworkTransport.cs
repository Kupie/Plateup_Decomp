using System;
using System.Collections.Generic;
using Kitchen.NetworkSupport;
using Platforms;

namespace Kitchen
{
	// Token: 0x02000006 RID: 6
	public interface INetworkTransport : ILiveness
	{
		// Token: 0x17000006 RID: 6
		// (get) Token: 0x0600000C RID: 12
		ConnectionType ConnectionType { get; }

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x0600000D RID: 13
		bool IsHosting { get; }

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x0600000E RID: 14
		bool ShouldBeActive { get; }

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x0600000F RID: 15
		TransportConnectionStatus ConnectionStatus { get; }

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000010 RID: 16
		TransportSendStatus SendStatus { get; }

		// Token: 0x06000011 RID: 17
		TransportSendResult Send(byte[] data);

		// Token: 0x06000012 RID: 18
		void Update();

		// Token: 0x14000001 RID: 1
		// (add) Token: 0x06000013 RID: 19
		// (remove) Token: 0x06000014 RID: 20
		event Action<INetworkTarget, byte[]> OnReceive;

		// Token: 0x06000015 RID: 21
		void Dispose();

		// Token: 0x06000016 RID: 22
		void Initialise();

		// Token: 0x06000017 RID: 23
		void RequestKickUser(INetworkTarget target);

		// Token: 0x06000018 RID: 24
		void RequestBanUser(INetworkTarget target);

		// Token: 0x06000019 RID: 25
		bool RequestJoinServer(INetworkTarget target);

		// Token: 0x0600001A RID: 26
		void RequestStartServer();

		// Token: 0x0600001B RID: 27
		string GetTargetName(INetworkTarget target);

		// Token: 0x0600001C RID: 28
		void RequestDisconnect();

		// Token: 0x0600001D RID: 29
		void RequestSuspend();

		// Token: 0x0600001E RID: 30
		void RequestUnsuspend();

		// Token: 0x0600001F RID: 31
		void SupplyInviteData(ref NetworkInviteData invite_data);

		// Token: 0x06000020 RID: 32
		bool IsTargetConnected(INetworkTarget target);

		// Token: 0x06000021 RID: 33
		string GetDebugInfo();

		// Token: 0x06000022 RID: 34
		void GetConnectedPlayers(ref List<NetworkTargetDescription> users);
	}
}
