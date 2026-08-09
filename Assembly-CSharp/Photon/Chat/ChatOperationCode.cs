using System;

namespace Photon.Chat
{
	// Token: 0x0200000F RID: 15
	public class ChatOperationCode
	{
		// Token: 0x0400005E RID: 94
		public const byte Authenticate = 230;

		// Token: 0x0400005F RID: 95
		public const byte Subscribe = 0;

		// Token: 0x04000060 RID: 96
		public const byte Unsubscribe = 1;

		// Token: 0x04000061 RID: 97
		public const byte Publish = 2;

		// Token: 0x04000062 RID: 98
		public const byte SendPrivate = 3;

		// Token: 0x04000063 RID: 99
		public const byte ChannelHistory = 4;

		// Token: 0x04000064 RID: 100
		public const byte UpdateStatus = 5;

		// Token: 0x04000065 RID: 101
		public const byte AddFriends = 6;

		// Token: 0x04000066 RID: 102
		public const byte RemoveFriends = 7;

		// Token: 0x04000067 RID: 103
		public const byte SetProperties = 8;
	}
}
