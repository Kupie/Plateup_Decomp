using System;

namespace Photon.Chat
{
	// Token: 0x0200000E RID: 14
	public class ChatEventCode
	{
		// Token: 0x04000053 RID: 83
		public const byte ChatMessages = 0;

		// Token: 0x04000054 RID: 84
		public const byte Users = 1;

		// Token: 0x04000055 RID: 85
		public const byte PrivateMessage = 2;

		// Token: 0x04000056 RID: 86
		public const byte FriendsList = 3;

		// Token: 0x04000057 RID: 87
		public const byte StatusUpdate = 4;

		// Token: 0x04000058 RID: 88
		public const byte Subscribe = 5;

		// Token: 0x04000059 RID: 89
		public const byte Unsubscribe = 6;

		// Token: 0x0400005A RID: 90
		public const byte PropertiesChanged = 7;

		// Token: 0x0400005B RID: 91
		public const byte UserSubscribed = 8;

		// Token: 0x0400005C RID: 92
		public const byte UserUnsubscribed = 9;

		// Token: 0x0400005D RID: 93
		public const byte ErrorInfo = 10;
	}
}
