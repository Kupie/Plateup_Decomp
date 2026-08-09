using System;
using ExitGames.Client.Photon;

namespace Photon.Chat
{
	// Token: 0x02000018 RID: 24
	public interface IChatClientListener
	{
		// Token: 0x0600009C RID: 156
		void DebugReturn(DebugLevel level, string message);

		// Token: 0x0600009D RID: 157
		void OnDisconnected();

		// Token: 0x0600009E RID: 158
		void OnConnected();

		// Token: 0x0600009F RID: 159
		void OnChatStateChange(ChatState state);

		// Token: 0x060000A0 RID: 160
		void OnGetMessages(string channelName, string[] senders, object[] messages);

		// Token: 0x060000A1 RID: 161
		void OnPrivateMessage(string sender, object message, string channelName);

		// Token: 0x060000A2 RID: 162
		void OnSubscribed(string[] channels, bool[] results);

		// Token: 0x060000A3 RID: 163
		void OnUnsubscribed(string[] channels);

		// Token: 0x060000A4 RID: 164
		void OnStatusUpdate(string user, int status, bool gotMessage, object message);

		// Token: 0x060000A5 RID: 165
		void OnUserSubscribed(string channel, string user);

		// Token: 0x060000A6 RID: 166
		void OnUserUnsubscribed(string channel, string user);
	}
}
