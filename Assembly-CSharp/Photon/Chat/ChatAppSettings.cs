using System;
using ExitGames.Client.Photon;

namespace Photon.Chat
{
	// Token: 0x0200000A RID: 10
	[Serializable]
	public class ChatAppSettings
	{
		// Token: 0x17000003 RID: 3
		// (get) Token: 0x0600001D RID: 29 RVA: 0x000028C9 File Offset: 0x00000AC9
		public bool IsDefaultNameServer
		{
			get
			{
				return string.IsNullOrEmpty(this.Server);
			}
		}

		// Token: 0x04000014 RID: 20
		public string AppIdChat;

		// Token: 0x04000015 RID: 21
		public string AppVersion;

		// Token: 0x04000016 RID: 22
		public string FixedRegion;

		// Token: 0x04000017 RID: 23
		public string Server;

		// Token: 0x04000018 RID: 24
		public ushort Port;

		// Token: 0x04000019 RID: 25
		public string ProxyServer;

		// Token: 0x0400001A RID: 26
		public ConnectionProtocol Protocol;

		// Token: 0x0400001B RID: 27
		public bool EnableProtocolFallback = true;

		// Token: 0x0400001C RID: 28
		public DebugLevel NetworkLogging = DebugLevel.ERROR;
	}
}
