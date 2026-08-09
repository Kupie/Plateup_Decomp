using System;

namespace Photon.Chat
{
	// Token: 0x02000008 RID: 8
	public class ChannelCreationOptions
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000016 RID: 22 RVA: 0x0000288B File Offset: 0x00000A8B
		// (set) Token: 0x06000017 RID: 23 RVA: 0x00002893 File Offset: 0x00000A93
		public bool PublishSubscribers { get; set; }

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000018 RID: 24 RVA: 0x0000289C File Offset: 0x00000A9C
		// (set) Token: 0x06000019 RID: 25 RVA: 0x000028A4 File Offset: 0x00000AA4
		public int MaxSubscribers { get; set; }

		// Token: 0x0400000F RID: 15
		public static ChannelCreationOptions Default = new ChannelCreationOptions();
	}
}
