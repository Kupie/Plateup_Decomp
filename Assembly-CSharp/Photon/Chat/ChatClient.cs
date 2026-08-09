using System;
using System.Collections.Generic;
using ExitGames.Client.Photon;

namespace Photon.Chat
{
	// Token: 0x0200000C RID: 12
	public class ChatClient : IPhotonPeerListener
	{
		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000032 RID: 50 RVA: 0x00002BDE File Offset: 0x00000DDE
		// (set) Token: 0x06000033 RID: 51 RVA: 0x00002BE6 File Offset: 0x00000DE6
		public bool EnableProtocolFallback { get; set; }

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000034 RID: 52 RVA: 0x00002BEF File Offset: 0x00000DEF
		// (set) Token: 0x06000035 RID: 53 RVA: 0x00002BF7 File Offset: 0x00000DF7
		public string NameServerAddress { get; private set; }

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000036 RID: 54 RVA: 0x00002C00 File Offset: 0x00000E00
		// (set) Token: 0x06000037 RID: 55 RVA: 0x00002C08 File Offset: 0x00000E08
		public string FrontendAddress { get; private set; }

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000038 RID: 56 RVA: 0x00002C11 File Offset: 0x00000E11
		// (set) Token: 0x06000039 RID: 57 RVA: 0x00002C19 File Offset: 0x00000E19
		public string ChatRegion
		{
			get
			{
				return this.chatRegion;
			}
			set
			{
				this.chatRegion = value;
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x0600003A RID: 58 RVA: 0x00002C22 File Offset: 0x00000E22
		// (set) Token: 0x0600003B RID: 59 RVA: 0x00002C2A File Offset: 0x00000E2A
		public ChatState State { get; private set; }

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x0600003C RID: 60 RVA: 0x00002C33 File Offset: 0x00000E33
		// (set) Token: 0x0600003D RID: 61 RVA: 0x00002C3B File Offset: 0x00000E3B
		public ChatDisconnectCause DisconnectedCause { get; private set; }

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x0600003E RID: 62 RVA: 0x00002C44 File Offset: 0x00000E44
		public bool CanChat
		{
			get
			{
				return this.State == ChatState.ConnectedToFrontEnd && this.HasPeer;
			}
		}

		// Token: 0x0600003F RID: 63 RVA: 0x00002C57 File Offset: 0x00000E57
		public bool CanChatInChannel(string channelName)
		{
			return this.CanChat && this.PublicChannels.ContainsKey(channelName) && !this.PublicChannelsUnsubscribing.Contains(channelName);
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000040 RID: 64 RVA: 0x00002C80 File Offset: 0x00000E80
		private bool HasPeer
		{
			get
			{
				return this.chatPeer != null;
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000041 RID: 65 RVA: 0x00002C8B File Offset: 0x00000E8B
		// (set) Token: 0x06000042 RID: 66 RVA: 0x00002C93 File Offset: 0x00000E93
		public string AppVersion { get; private set; }

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000043 RID: 67 RVA: 0x00002C9C File Offset: 0x00000E9C
		// (set) Token: 0x06000044 RID: 68 RVA: 0x00002CA4 File Offset: 0x00000EA4
		public string AppId { get; private set; }

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000045 RID: 69 RVA: 0x00002CAD File Offset: 0x00000EAD
		// (set) Token: 0x06000046 RID: 70 RVA: 0x00002CB5 File Offset: 0x00000EB5
		public AuthenticationValues AuthValues { get; set; }

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x06000047 RID: 71 RVA: 0x00002CBE File Offset: 0x00000EBE
		// (set) Token: 0x06000048 RID: 72 RVA: 0x00002CD5 File Offset: 0x00000ED5
		public string UserId
		{
			get
			{
				if (this.AuthValues == null)
				{
					return null;
				}
				return this.AuthValues.UserId;
			}
			private set
			{
				if (this.AuthValues == null)
				{
					this.AuthValues = new AuthenticationValues();
				}
				this.AuthValues.UserId = value;
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000049 RID: 73 RVA: 0x00002CF6 File Offset: 0x00000EF6
		// (set) Token: 0x0600004A RID: 74 RVA: 0x00002CFE File Offset: 0x00000EFE
		public bool UseBackgroundWorkerForSending { get; set; }

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x0600004B RID: 75 RVA: 0x00002D07 File Offset: 0x00000F07
		// (set) Token: 0x0600004C RID: 76 RVA: 0x00002D14 File Offset: 0x00000F14
		public ConnectionProtocol TransportProtocol
		{
			get
			{
				return this.chatPeer.TransportProtocol;
			}
			set
			{
				if (this.chatPeer == null || this.chatPeer.PeerState != PeerStateValue.Disconnected)
				{
					this.listener.DebugReturn(DebugLevel.WARNING, "Can't set TransportProtocol. Disconnect first! " + ((this.chatPeer != null) ? ("PeerState: " + this.chatPeer.PeerState.ToString()) : "The chatPeer is null."));
					return;
				}
				this.chatPeer.TransportProtocol = value;
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x0600004D RID: 77 RVA: 0x00002D8B File Offset: 0x00000F8B
		public Dictionary<ConnectionProtocol, Type> SocketImplementationConfig
		{
			get
			{
				return this.chatPeer.SocketImplementationConfig;
			}
		}

		// Token: 0x0600004E RID: 78 RVA: 0x00002D98 File Offset: 0x00000F98
		public ChatClient(IChatClientListener listener, ConnectionProtocol protocol = ConnectionProtocol.Udp)
		{
			this.listener = listener;
			this.State = ChatState.Uninitialized;
			this.chatPeer = new ChatPeer(this, protocol);
			this.chatPeer.SerializationProtocolType = SerializationProtocol.GpBinaryV18;
			this.PublicChannels = new Dictionary<string, ChatChannel>();
			this.PrivateChannels = new Dictionary<string, ChatChannel>();
			this.PublicChannelsUnsubscribing = new HashSet<string>();
		}

		// Token: 0x0600004F RID: 79 RVA: 0x00002E10 File Offset: 0x00001010
		public bool ConnectUsingSettings(ChatAppSettings appSettings)
		{
			if (appSettings == null)
			{
				this.listener.DebugReturn(DebugLevel.ERROR, "ConnectUsingSettings failed. The appSettings can't be null.'");
				return false;
			}
			if (!string.IsNullOrEmpty(appSettings.FixedRegion))
			{
				this.ChatRegion = appSettings.FixedRegion;
			}
			this.DebugOut = appSettings.NetworkLogging;
			this.TransportProtocol = appSettings.Protocol;
			this.EnableProtocolFallback = appSettings.EnableProtocolFallback;
			if (!appSettings.IsDefaultNameServer)
			{
				this.chatPeer.NameServerHost = appSettings.Server;
				this.chatPeer.NameServerPortOverride = appSettings.Port;
			}
			this.ProxyServerAddress = appSettings.ProxyServer;
			return this.Connect(appSettings.AppIdChat, appSettings.AppVersion, this.AuthValues);
		}

		// Token: 0x06000050 RID: 80 RVA: 0x00002EC0 File Offset: 0x000010C0
		public bool Connect(string appId, string appVersion, AuthenticationValues authValues)
		{
			this.chatPeer.TimePingInterval = 3000;
			this.DisconnectedCause = ChatDisconnectCause.None;
			if (authValues != null)
			{
				this.AuthValues = authValues;
			}
			this.AppId = appId;
			this.AppVersion = appVersion;
			this.didAuthenticate = false;
			this.chatPeer.QuickResendAttempts = 2;
			this.chatPeer.SentCountAllowance = 7;
			this.PublicChannels.Clear();
			this.PrivateChannels.Clear();
			this.PublicChannelsUnsubscribing.Clear();
			this.NameServerAddress = this.chatPeer.NameServerAddress;
			bool flag = this.chatPeer.Connect(this.NameServerAddress, this.ProxyServerAddress, "NameServer", null, null);
			if (flag)
			{
				this.State = ChatState.ConnectingToNameServer;
			}
			if (this.UseBackgroundWorkerForSending)
			{
				SupportClass.StartBackgroundCalls(new Func<bool>(this.SendOutgoingInBackground), this.msDeltaForServiceCalls, "ChatClient Service Thread");
			}
			return flag;
		}

		// Token: 0x06000051 RID: 81 RVA: 0x00002F9A File Offset: 0x0000119A
		public bool ConnectAndSetStatus(string appId, string appVersion, AuthenticationValues authValues, int status = 2, object message = null)
		{
			this.statusToSetWhenConnected = new int?(status);
			this.messageToSetWhenConnected = message;
			return this.Connect(appId, appVersion, authValues);
		}

		// Token: 0x06000052 RID: 82 RVA: 0x00002FBC File Offset: 0x000011BC
		public void Service()
		{
			while (this.HasPeer && this.chatPeer.DispatchIncomingCommands())
			{
			}
			if (!this.UseBackgroundWorkerForSending && (Environment.TickCount - this.msTimestampOfLastServiceCall > this.msDeltaForServiceCalls || this.msTimestampOfLastServiceCall == 0))
			{
				this.msTimestampOfLastServiceCall = Environment.TickCount;
				while (this.HasPeer && this.chatPeer.SendOutgoingCommands())
				{
				}
			}
		}

		// Token: 0x06000053 RID: 83 RVA: 0x00003022 File Offset: 0x00001222
		private bool SendOutgoingInBackground()
		{
			while (this.HasPeer && this.chatPeer.SendOutgoingCommands())
			{
			}
			return this.State != ChatState.Disconnected;
		}

		// Token: 0x06000054 RID: 84 RVA: 0x00003046 File Offset: 0x00001246
		[Obsolete("Better use UseBackgroundWorkerForSending and Service().")]
		public void SendAcksOnly()
		{
			if (this.HasPeer)
			{
				this.chatPeer.SendAcksOnly();
			}
		}

		// Token: 0x06000055 RID: 85 RVA: 0x0000305C File Offset: 0x0000125C
		public void Disconnect(ChatDisconnectCause cause = ChatDisconnectCause.DisconnectByClientLogic)
		{
			if (this.HasPeer && this.chatPeer.PeerState != PeerStateValue.Disconnected)
			{
				this.State = ChatState.Disconnecting;
				this.DisconnectedCause = cause;
				this.chatPeer.Disconnect();
			}
		}

		// Token: 0x06000056 RID: 86 RVA: 0x0000308D File Offset: 0x0000128D
		public void StopThread()
		{
			if (this.HasPeer)
			{
				this.chatPeer.StopThread();
			}
		}

		// Token: 0x06000057 RID: 87 RVA: 0x000030A2 File Offset: 0x000012A2
		public bool Subscribe(string[] channels)
		{
			return this.Subscribe(channels, 0);
		}

		// Token: 0x06000058 RID: 88 RVA: 0x000030AC File Offset: 0x000012AC
		public bool Subscribe(string[] channels, int[] lastMsgIds)
		{
			if (!this.CanChat)
			{
				if (this.DebugOut >= DebugLevel.ERROR)
				{
					this.listener.DebugReturn(DebugLevel.ERROR, "Subscribe called while not connected to front end server.");
				}
				return false;
			}
			if (channels == null || channels.Length == 0)
			{
				if (this.DebugOut >= DebugLevel.WARNING)
				{
					this.listener.DebugReturn(DebugLevel.WARNING, "Subscribe can't be called for empty or null channels-list.");
				}
				return false;
			}
			for (int i = 0; i < channels.Length; i++)
			{
				if (string.IsNullOrEmpty(channels[i]))
				{
					if (this.DebugOut >= DebugLevel.ERROR)
					{
						this.listener.DebugReturn(DebugLevel.ERROR, string.Format("Subscribe can't be called with a null or empty channel name at index {0}.", i));
					}
					return false;
				}
			}
			if (lastMsgIds == null || lastMsgIds.Length != channels.Length)
			{
				if (this.DebugOut >= DebugLevel.ERROR)
				{
					this.listener.DebugReturn(DebugLevel.ERROR, "Subscribe can't be called when \"lastMsgIds\" array is null or does not have the same length as \"channels\" array.");
				}
				return false;
			}
			Dictionary<byte, object> dictionary = new Dictionary<byte, object>
			{
				{ 0, channels },
				{ 9, lastMsgIds },
				{ 14, -1 }
			};
			return this.chatPeer.SendOperation(0, dictionary, SendOptions.SendReliable);
		}

		// Token: 0x06000059 RID: 89 RVA: 0x000031A0 File Offset: 0x000013A0
		public bool Subscribe(string[] channels, int messagesFromHistory)
		{
			if (!this.CanChat)
			{
				if (this.DebugOut >= DebugLevel.ERROR)
				{
					this.listener.DebugReturn(DebugLevel.ERROR, "Subscribe called while not connected to front end server.");
				}
				return false;
			}
			if (channels == null || channels.Length == 0)
			{
				if (this.DebugOut >= DebugLevel.WARNING)
				{
					this.listener.DebugReturn(DebugLevel.WARNING, "Subscribe can't be called for empty or null channels-list.");
				}
				return false;
			}
			return this.SendChannelOperation(channels, 0, messagesFromHistory);
		}

		// Token: 0x0600005A RID: 90 RVA: 0x00003200 File Offset: 0x00001400
		public bool Unsubscribe(string[] channels)
		{
			if (!this.CanChat)
			{
				if (this.DebugOut >= DebugLevel.ERROR)
				{
					this.listener.DebugReturn(DebugLevel.ERROR, "Unsubscribe called while not connected to front end server.");
				}
				return false;
			}
			if (channels == null || channels.Length == 0)
			{
				if (this.DebugOut >= DebugLevel.WARNING)
				{
					this.listener.DebugReturn(DebugLevel.WARNING, "Unsubscribe can't be called for empty or null channels-list.");
				}
				return false;
			}
			foreach (string text in channels)
			{
				this.PublicChannelsUnsubscribing.Add(text);
			}
			return this.SendChannelOperation(channels, 1, 0);
		}

		// Token: 0x0600005B RID: 91 RVA: 0x0000327E File Offset: 0x0000147E
		public bool PublishMessage(string channelName, object message, bool forwardAsWebhook = false)
		{
			return this.publishMessage(channelName, message, true, forwardAsWebhook);
		}

		// Token: 0x0600005C RID: 92 RVA: 0x0000328A File Offset: 0x0000148A
		internal bool PublishMessageUnreliable(string channelName, object message, bool forwardAsWebhook = false)
		{
			return this.publishMessage(channelName, message, false, forwardAsWebhook);
		}

		// Token: 0x0600005D RID: 93 RVA: 0x00003298 File Offset: 0x00001498
		private bool publishMessage(string channelName, object message, bool reliable, bool forwardAsWebhook = false)
		{
			if (!this.CanChat)
			{
				if (this.DebugOut >= DebugLevel.ERROR)
				{
					this.listener.DebugReturn(DebugLevel.ERROR, "PublishMessage called while not connected to front end server.");
				}
				return false;
			}
			if (string.IsNullOrEmpty(channelName) || message == null)
			{
				if (this.DebugOut >= DebugLevel.WARNING)
				{
					this.listener.DebugReturn(DebugLevel.WARNING, "PublishMessage parameters must be non-null and not empty.");
				}
				return false;
			}
			Dictionary<byte, object> dictionary = new Dictionary<byte, object>
			{
				{ 1, channelName },
				{ 3, message }
			};
			if (forwardAsWebhook)
			{
				dictionary.Add(21, 1);
			}
			return this.chatPeer.SendOperation(2, dictionary, new SendOptions
			{
				Reliability = reliable
			});
		}

		// Token: 0x0600005E RID: 94 RVA: 0x00003336 File Offset: 0x00001536
		public bool SendPrivateMessage(string target, object message, bool forwardAsWebhook = false)
		{
			return this.SendPrivateMessage(target, message, false, forwardAsWebhook);
		}

		// Token: 0x0600005F RID: 95 RVA: 0x00003342 File Offset: 0x00001542
		public bool SendPrivateMessage(string target, object message, bool encrypt, bool forwardAsWebhook)
		{
			return this.sendPrivateMessage(target, message, encrypt, true, forwardAsWebhook);
		}

		// Token: 0x06000060 RID: 96 RVA: 0x00003350 File Offset: 0x00001550
		internal bool SendPrivateMessageUnreliable(string target, object message, bool encrypt, bool forwardAsWebhook = false)
		{
			return this.sendPrivateMessage(target, message, encrypt, false, forwardAsWebhook);
		}

		// Token: 0x06000061 RID: 97 RVA: 0x00003360 File Offset: 0x00001560
		private bool sendPrivateMessage(string target, object message, bool encrypt, bool reliable, bool forwardAsWebhook = false)
		{
			if (!this.CanChat)
			{
				if (this.DebugOut >= DebugLevel.ERROR)
				{
					this.listener.DebugReturn(DebugLevel.ERROR, "SendPrivateMessage called while not connected to front end server.");
				}
				return false;
			}
			if (string.IsNullOrEmpty(target) || message == null)
			{
				if (this.DebugOut >= DebugLevel.WARNING)
				{
					this.listener.DebugReturn(DebugLevel.WARNING, "SendPrivateMessage parameters must be non-null and not empty.");
				}
				return false;
			}
			Dictionary<byte, object> dictionary = new Dictionary<byte, object>
			{
				{ 225, target },
				{ 3, message }
			};
			if (forwardAsWebhook)
			{
				dictionary.Add(21, 1);
			}
			return this.chatPeer.SendOperation(3, dictionary, new SendOptions
			{
				Reliability = reliable,
				Encrypt = encrypt
			});
		}

		// Token: 0x06000062 RID: 98 RVA: 0x0000340C File Offset: 0x0000160C
		private bool SetOnlineStatus(int status, object message, bool skipMessage)
		{
			if (!this.CanChat)
			{
				if (this.DebugOut >= DebugLevel.ERROR)
				{
					this.listener.DebugReturn(DebugLevel.ERROR, "SetOnlineStatus called while not connected to front end server.");
				}
				return false;
			}
			Dictionary<byte, object> dictionary = new Dictionary<byte, object> { { 10, status } };
			if (skipMessage)
			{
				dictionary[12] = true;
			}
			else
			{
				dictionary[3] = message;
			}
			return this.chatPeer.SendOperation(5, dictionary, SendOptions.SendReliable);
		}

		// Token: 0x06000063 RID: 99 RVA: 0x0000347E File Offset: 0x0000167E
		public bool SetOnlineStatus(int status)
		{
			return this.SetOnlineStatus(status, null, true);
		}

		// Token: 0x06000064 RID: 100 RVA: 0x00003489 File Offset: 0x00001689
		public bool SetOnlineStatus(int status, object message)
		{
			return this.SetOnlineStatus(status, message, false);
		}

		// Token: 0x06000065 RID: 101 RVA: 0x00003494 File Offset: 0x00001694
		public bool AddFriends(string[] friends)
		{
			if (!this.CanChat)
			{
				if (this.DebugOut >= DebugLevel.ERROR)
				{
					this.listener.DebugReturn(DebugLevel.ERROR, "AddFriends called while not connected to front end server.");
				}
				return false;
			}
			if (friends == null || friends.Length == 0)
			{
				if (this.DebugOut >= DebugLevel.WARNING)
				{
					this.listener.DebugReturn(DebugLevel.WARNING, "AddFriends can't be called for empty or null list.");
				}
				return false;
			}
			if (friends.Length > 1024)
			{
				if (this.DebugOut >= DebugLevel.WARNING)
				{
					this.listener.DebugReturn(DebugLevel.WARNING, "AddFriends max list size exceeded: " + friends.Length.ToString() + " > " + 1024.ToString());
				}
				return false;
			}
			Dictionary<byte, object> dictionary = new Dictionary<byte, object> { { 11, friends } };
			return this.chatPeer.SendOperation(6, dictionary, SendOptions.SendReliable);
		}

		// Token: 0x06000066 RID: 102 RVA: 0x00003554 File Offset: 0x00001754
		public bool RemoveFriends(string[] friends)
		{
			if (!this.CanChat)
			{
				if (this.DebugOut >= DebugLevel.ERROR)
				{
					this.listener.DebugReturn(DebugLevel.ERROR, "RemoveFriends called while not connected to front end server.");
				}
				return false;
			}
			if (friends == null || friends.Length == 0)
			{
				if (this.DebugOut >= DebugLevel.WARNING)
				{
					this.listener.DebugReturn(DebugLevel.WARNING, "RemoveFriends can't be called for empty or null list.");
				}
				return false;
			}
			if (friends.Length > 1024)
			{
				if (this.DebugOut >= DebugLevel.WARNING)
				{
					this.listener.DebugReturn(DebugLevel.WARNING, "RemoveFriends max list size exceeded: " + friends.Length.ToString() + " > " + 1024.ToString());
				}
				return false;
			}
			Dictionary<byte, object> dictionary = new Dictionary<byte, object> { { 11, friends } };
			return this.chatPeer.SendOperation(7, dictionary, SendOptions.SendReliable);
		}

		// Token: 0x06000067 RID: 103 RVA: 0x00003611 File Offset: 0x00001811
		public string GetPrivateChannelNameByUser(string userName)
		{
			return string.Format("{0}:{1}", this.UserId, userName);
		}

		// Token: 0x06000068 RID: 104 RVA: 0x00003624 File Offset: 0x00001824
		public bool TryGetChannel(string channelName, bool isPrivate, out ChatChannel channel)
		{
			if (!isPrivate)
			{
				return this.PublicChannels.TryGetValue(channelName, out channel);
			}
			return this.PrivateChannels.TryGetValue(channelName, out channel);
		}

		// Token: 0x06000069 RID: 105 RVA: 0x00003644 File Offset: 0x00001844
		public bool TryGetChannel(string channelName, out ChatChannel channel)
		{
			return this.PublicChannels.TryGetValue(channelName, out channel) || this.PrivateChannels.TryGetValue(channelName, out channel);
		}

		// Token: 0x0600006A RID: 106 RVA: 0x00003664 File Offset: 0x00001864
		public bool TryGetPrivateChannelByUser(string userId, out ChatChannel channel)
		{
			channel = null;
			if (string.IsNullOrEmpty(userId))
			{
				return false;
			}
			string privateChannelNameByUser = this.GetPrivateChannelNameByUser(userId);
			return this.TryGetChannel(privateChannelNameByUser, true, out channel);
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x0600006C RID: 108 RVA: 0x0000369D File Offset: 0x0000189D
		// (set) Token: 0x0600006B RID: 107 RVA: 0x0000368F File Offset: 0x0000188F
		public DebugLevel DebugOut
		{
			get
			{
				return this.chatPeer.DebugOut;
			}
			set
			{
				this.chatPeer.DebugOut = value;
			}
		}

		// Token: 0x0600006D RID: 109 RVA: 0x000036AA File Offset: 0x000018AA
		void IPhotonPeerListener.DebugReturn(DebugLevel level, string message)
		{
			this.listener.DebugReturn(level, message);
		}

		// Token: 0x0600006E RID: 110 RVA: 0x000036BC File Offset: 0x000018BC
		void IPhotonPeerListener.OnEvent(EventData eventData)
		{
			switch (eventData.Code)
			{
			case 0:
				this.HandleChatMessagesEvent(eventData);
				return;
			case 1:
			case 3:
			case 7:
				break;
			case 2:
				this.HandlePrivateMessageEvent(eventData);
				return;
			case 4:
				this.HandleStatusUpdate(eventData);
				return;
			case 5:
				this.HandleSubscribeEvent(eventData);
				return;
			case 6:
				this.HandleUnsubscribeEvent(eventData);
				return;
			case 8:
				this.HandleUserSubscribedEvent(eventData);
				return;
			case 9:
				this.HandleUserUnsubscribedEvent(eventData);
				break;
			default:
				return;
			}
		}

		// Token: 0x0600006F RID: 111 RVA: 0x00003738 File Offset: 0x00001938
		void IPhotonPeerListener.OnOperationResponse(OperationResponse operationResponse)
		{
			byte operationCode = operationResponse.OperationCode;
			if (operationCode > 3 && operationCode == 230)
			{
				this.HandleAuthResponse(operationResponse);
				return;
			}
			if (operationResponse.ReturnCode != 0 && this.DebugOut >= DebugLevel.ERROR)
			{
				if (operationResponse.ReturnCode == -2)
				{
					this.listener.DebugReturn(DebugLevel.ERROR, string.Format("Chat Operation {0} unknown on server. Check your AppId and make sure it's for a Chat application.", operationResponse.OperationCode));
					return;
				}
				this.listener.DebugReturn(DebugLevel.ERROR, string.Format("Chat Operation {0} failed (Code: {1}). Debug Message: {2}", operationResponse.OperationCode, operationResponse.ReturnCode, operationResponse.DebugMessage));
			}
		}

		// Token: 0x06000070 RID: 112 RVA: 0x000037D0 File Offset: 0x000019D0
		void IPhotonPeerListener.OnStatusChanged(StatusCode statusCode)
		{
			switch (statusCode)
			{
			case StatusCode.SecurityExceptionOnConnect:
			case StatusCode.ExceptionOnConnect:
				break;
			case StatusCode.Connect:
				if (!this.chatPeer.IsProtocolSecure)
				{
					if (!this.chatPeer.EstablishEncryption() && this.DebugOut >= DebugLevel.ERROR)
					{
						this.listener.DebugReturn(DebugLevel.ERROR, "Error establishing encryption");
					}
				}
				else
				{
					this.TryAuthenticateOnNameServer();
				}
				if (this.State == ChatState.ConnectingToNameServer)
				{
					this.State = ChatState.ConnectedToNameServer;
					this.listener.OnChatStateChange(this.State);
					return;
				}
				if (this.State == ChatState.ConnectingToFrontEnd && !this.AuthenticateOnFrontEnd() && this.DebugOut >= DebugLevel.ERROR)
				{
					this.listener.DebugReturn(DebugLevel.ERROR, string.Format("Error authenticating on frontend! Check log output, AuthValues and if you're connected. State: {0}", this.State));
					return;
				}
				return;
			case StatusCode.Disconnect:
			{
				ChatState state = this.State;
				if (state != ChatState.Authenticated)
				{
					if (state != ChatState.Disconnecting)
					{
						if (state == ChatState.ConnectWithFallbackProtocol)
						{
							this.EnableProtocolFallback = false;
							this.chatPeer.NameServerPortOverride = 0;
							this.chatPeer.TransportProtocol = ((this.chatPeer.TransportProtocol == ConnectionProtocol.Tcp) ? ConnectionProtocol.Udp : ConnectionProtocol.Tcp);
							this.Connect(this.AppId, this.AppVersion, null);
							return;
						}
						string empty = string.Empty;
						this.listener.DebugReturn(DebugLevel.WARNING, string.Format("Got a unexpected Disconnect in ChatState: {0}. Server: {1} Trace: {2}", this.State, this.chatPeer.ServerAddress, empty));
					}
					if (this.AuthValues != null)
					{
						this.AuthValues.Token = null;
					}
					this.State = ChatState.Disconnected;
					this.listener.OnChatStateChange(ChatState.Disconnected);
					this.listener.OnDisconnected();
					return;
				}
				this.ConnectToFrontEnd();
				return;
			}
			case StatusCode.Exception:
				goto IL_0212;
			default:
				switch (statusCode)
				{
				case StatusCode.ExceptionOnReceive:
					goto IL_0212;
				case StatusCode.TimeoutDisconnect:
					this.DisconnectedCause = ChatDisconnectCause.ClientTimeout;
					if (this.EnableProtocolFallback && this.State == ChatState.ConnectingToNameServer)
					{
						this.State = ChatState.ConnectWithFallbackProtocol;
						return;
					}
					this.Disconnect(ChatDisconnectCause.ClientTimeout);
					return;
				case StatusCode.DisconnectByServerTimeout:
					this.Disconnect(ChatDisconnectCause.ServerTimeout);
					return;
				case StatusCode.DisconnectByServerUserLimit:
					this.listener.DebugReturn(DebugLevel.ERROR, "This connection was rejected due to the apps CCU limit.");
					this.Disconnect(ChatDisconnectCause.MaxCcuReached);
					return;
				case StatusCode.DisconnectByServerLogic:
					this.Disconnect(ChatDisconnectCause.DisconnectByServerLogic);
					return;
				case StatusCode.DisconnectByServerReasonUnknown:
					this.Disconnect(ChatDisconnectCause.DisconnectByServerReasonUnknown);
					return;
				case (StatusCode)1045:
				case (StatusCode)1046:
				case (StatusCode)1047:
					return;
				case StatusCode.EncryptionEstablished:
					this.TryAuthenticateOnNameServer();
					return;
				case StatusCode.EncryptionFailedToEstablish:
					break;
				default:
					return;
				}
				break;
			}
			this.DisconnectedCause = ChatDisconnectCause.ExceptionOnConnect;
			if (this.EnableProtocolFallback && this.State == ChatState.ConnectingToNameServer)
			{
				this.State = ChatState.ConnectWithFallbackProtocol;
				return;
			}
			this.Disconnect(ChatDisconnectCause.ExceptionOnConnect);
			return;
			IL_0212:
			this.Disconnect(ChatDisconnectCause.Exception);
		}

		// Token: 0x06000071 RID: 113 RVA: 0x00003A38 File Offset: 0x00001C38
		private void TryAuthenticateOnNameServer()
		{
			if (!this.didAuthenticate)
			{
				this.didAuthenticate = this.chatPeer.AuthenticateOnNameServer(this.AppId, this.AppVersion, this.ChatRegion, this.AuthValues);
				if (!this.didAuthenticate && this.DebugOut >= DebugLevel.ERROR)
				{
					this.listener.DebugReturn(DebugLevel.ERROR, string.Format("Error calling OpAuthenticate! Did not work on NameServer. Check log output, AuthValues and if you're connected. State: {0}", this.State));
				}
			}
		}

		// Token: 0x06000072 RID: 114 RVA: 0x00003AA8 File Offset: 0x00001CA8
		private bool SendChannelOperation(string[] channels, byte operation, int historyLength)
		{
			Dictionary<byte, object> dictionary = new Dictionary<byte, object> { { 0, channels } };
			if (historyLength != 0)
			{
				dictionary.Add(14, historyLength);
			}
			return this.chatPeer.SendOperation(operation, dictionary, SendOptions.SendReliable);
		}

		// Token: 0x06000073 RID: 115 RVA: 0x00003AE8 File Offset: 0x00001CE8
		private void HandlePrivateMessageEvent(EventData eventData)
		{
			object obj = eventData.Parameters[3];
			string text = (string)eventData.Parameters[5];
			int num = (int)eventData.Parameters[8];
			string text3;
			if (this.UserId != null && this.UserId.Equals(text))
			{
				string text2 = (string)eventData.Parameters[225];
				text3 = this.GetPrivateChannelNameByUser(text2);
			}
			else
			{
				text3 = this.GetPrivateChannelNameByUser(text);
			}
			ChatChannel chatChannel;
			if (!this.PrivateChannels.TryGetValue(text3, out chatChannel))
			{
				chatChannel = new ChatChannel(text3);
				chatChannel.IsPrivate = true;
				chatChannel.MessageLimit = this.MessageLimit;
				this.PrivateChannels.Add(chatChannel.Name, chatChannel);
			}
			chatChannel.Add(text, obj, num);
			this.listener.OnPrivateMessage(text, obj, text3);
		}

		// Token: 0x06000074 RID: 116 RVA: 0x00003BC0 File Offset: 0x00001DC0
		private void HandleChatMessagesEvent(EventData eventData)
		{
			object[] array = (object[])eventData.Parameters[2];
			string[] array2 = (string[])eventData.Parameters[4];
			string text = (string)eventData.Parameters[1];
			int num = (int)eventData.Parameters[8];
			ChatChannel chatChannel;
			if (!this.PublicChannels.TryGetValue(text, out chatChannel))
			{
				if (this.DebugOut >= DebugLevel.WARNING)
				{
					this.listener.DebugReturn(DebugLevel.WARNING, "Channel " + text + " for incoming message event not found.");
				}
				return;
			}
			chatChannel.Add(array2, array, num);
			this.listener.OnGetMessages(text, array2, array);
		}

		// Token: 0x06000075 RID: 117 RVA: 0x00003C64 File Offset: 0x00001E64
		private void HandleSubscribeEvent(EventData eventData)
		{
			string[] array = (string[])eventData.Parameters[0];
			bool[] array2 = (bool[])eventData.Parameters[15];
			for (int i = 0; i < array.Length; i++)
			{
				if (array2[i])
				{
					string text = array[i];
					ChatChannel chatChannel;
					if (!this.PublicChannels.TryGetValue(text, out chatChannel))
					{
						chatChannel = new ChatChannel(text);
						chatChannel.MessageLimit = this.MessageLimit;
						this.PublicChannels.Add(chatChannel.Name, chatChannel);
					}
					object obj;
					if (eventData.Parameters.TryGetValue(22, out obj))
					{
						Dictionary<object, object> dictionary = obj as Dictionary<object, object>;
						chatChannel.ReadChannelProperties(dictionary);
					}
					if (chatChannel.PublishSubscribers)
					{
						chatChannel.AddSubscriber(this.UserId);
					}
					if (eventData.Parameters.TryGetValue(23, out obj))
					{
						string[] array3 = obj as string[];
						chatChannel.AddSubscribers(array3);
					}
				}
			}
			this.listener.OnSubscribed(array, array2);
		}

		// Token: 0x06000076 RID: 118 RVA: 0x00003D5C File Offset: 0x00001F5C
		private void HandleUnsubscribeEvent(EventData eventData)
		{
			foreach (string text in (string[])eventData[0])
			{
				this.PublicChannels.Remove(text);
				this.PublicChannelsUnsubscribing.Remove(text);
			}
			string[] array;
			this.listener.OnUnsubscribed(array);
		}

		// Token: 0x06000077 RID: 119 RVA: 0x00003DB0 File Offset: 0x00001FB0
		private void HandleAuthResponse(OperationResponse operationResponse)
		{
			if (this.DebugOut >= DebugLevel.INFO)
			{
				this.listener.DebugReturn(DebugLevel.INFO, operationResponse.ToStringFull() + " on: " + this.chatPeer.NameServerAddress);
			}
			if (operationResponse.ReturnCode == 0)
			{
				if (this.State == ChatState.ConnectedToNameServer)
				{
					this.State = ChatState.Authenticated;
					this.listener.OnChatStateChange(this.State);
					if (operationResponse.Parameters.ContainsKey(221))
					{
						if (this.AuthValues == null)
						{
							this.AuthValues = new AuthenticationValues();
						}
						this.AuthValues.Token = operationResponse[221];
						this.FrontendAddress = (string)operationResponse[230];
						this.chatPeer.Disconnect();
					}
					else if (this.DebugOut >= DebugLevel.ERROR)
					{
						this.listener.DebugReturn(DebugLevel.ERROR, "No secret in authentication response.");
					}
					if (operationResponse.Parameters.ContainsKey(225))
					{
						string text = operationResponse.Parameters[225] as string;
						if (!string.IsNullOrEmpty(text))
						{
							this.UserId = text;
							this.listener.DebugReturn(DebugLevel.INFO, string.Format("Received your UserID from server. Updating local value to: {0}", this.UserId));
							return;
						}
					}
				}
				else if (this.State == ChatState.ConnectingToFrontEnd)
				{
					this.State = ChatState.ConnectedToFrontEnd;
					this.listener.OnChatStateChange(this.State);
					this.listener.OnConnected();
					if (this.statusToSetWhenConnected != null)
					{
						this.SetOnlineStatus(this.statusToSetWhenConnected.Value, this.messageToSetWhenConnected);
						this.statusToSetWhenConnected = null;
						return;
					}
				}
			}
			else
			{
				short returnCode = operationResponse.ReturnCode;
				if (returnCode != -3)
				{
					switch (returnCode)
					{
					case 32753:
						this.DisconnectedCause = ChatDisconnectCause.AuthenticationTicketExpired;
						break;
					case 32754:
						break;
					case 32755:
						this.DisconnectedCause = ChatDisconnectCause.CustomAuthenticationFailed;
						break;
					case 32756:
						this.DisconnectedCause = ChatDisconnectCause.InvalidRegion;
						break;
					case 32757:
						this.DisconnectedCause = ChatDisconnectCause.MaxCcuReached;
						break;
					default:
						if (returnCode == 32767)
						{
							this.DisconnectedCause = ChatDisconnectCause.InvalidAuthentication;
						}
						break;
					}
				}
				else
				{
					this.DisconnectedCause = ChatDisconnectCause.OperationNotAllowedInCurrentState;
				}
				if (this.DebugOut >= DebugLevel.ERROR)
				{
					this.listener.DebugReturn(DebugLevel.ERROR, string.Format("{0} ClientState: {1} ServerAddress: {2}", operationResponse.ToStringFull(), this.State, this.chatPeer.ServerAddress));
				}
				this.Disconnect(this.DisconnectedCause);
			}
		}

		// Token: 0x06000078 RID: 120 RVA: 0x00004008 File Offset: 0x00002208
		private void HandleStatusUpdate(EventData eventData)
		{
			string text = (string)eventData.Parameters[5];
			int num = (int)eventData.Parameters[10];
			object obj = null;
			bool flag = eventData.Parameters.ContainsKey(3);
			if (flag)
			{
				obj = eventData.Parameters[3];
			}
			this.listener.OnStatusUpdate(text, num, flag, obj);
		}

		// Token: 0x06000079 RID: 121 RVA: 0x00004068 File Offset: 0x00002268
		private bool ConnectToFrontEnd()
		{
			this.State = ChatState.ConnectingToFrontEnd;
			if (this.DebugOut >= DebugLevel.INFO)
			{
				this.listener.DebugReturn(DebugLevel.INFO, "Connecting to frontend " + this.FrontendAddress);
			}
			if (!this.chatPeer.Connect(this.FrontendAddress, this.ProxyServerAddress, "chat", null, null))
			{
				if (this.DebugOut >= DebugLevel.ERROR)
				{
					this.listener.DebugReturn(DebugLevel.ERROR, string.Format("Connecting to frontend {0} failed.", this.FrontendAddress));
				}
				return false;
			}
			return true;
		}

		// Token: 0x0600007A RID: 122 RVA: 0x000040EC File Offset: 0x000022EC
		private bool AuthenticateOnFrontEnd()
		{
			if (this.AuthValues == null)
			{
				if (this.DebugOut >= DebugLevel.ERROR)
				{
					this.listener.DebugReturn(DebugLevel.ERROR, "Can't authenticate on front end server. Authentication Values are not set");
				}
				return false;
			}
			if (this.AuthValues.Token == null)
			{
				if (this.DebugOut >= DebugLevel.ERROR)
				{
					this.listener.DebugReturn(DebugLevel.ERROR, "Can't authenticate on front end server. Secret (AuthValues.Token) is not set");
				}
				return false;
			}
			Dictionary<byte, object> dictionary = new Dictionary<byte, object> { 
			{
				221,
				this.AuthValues.Token
			} };
			if (this.PrivateChatHistoryLength > -1)
			{
				dictionary[14] = this.PrivateChatHistoryLength;
			}
			return this.chatPeer.SendOperation(230, dictionary, SendOptions.SendReliable);
		}

		// Token: 0x0600007B RID: 123 RVA: 0x00004194 File Offset: 0x00002394
		private void HandleUserUnsubscribedEvent(EventData eventData)
		{
			string text = eventData.Parameters[1] as string;
			string text2 = eventData.Parameters[225] as string;
			ChatChannel chatChannel;
			if (this.PublicChannels.TryGetValue(text, out chatChannel))
			{
				if (!chatChannel.PublishSubscribers && this.DebugOut >= DebugLevel.WARNING)
				{
					this.listener.DebugReturn(DebugLevel.WARNING, string.Format("Channel \"{0}\" for incoming UserUnsubscribed (\"{1}\") event does not have PublishSubscribers enabled.", text, text2));
				}
				if (!chatChannel.RemoveSubscriber(text2) && this.DebugOut >= DebugLevel.WARNING)
				{
					this.listener.DebugReturn(DebugLevel.WARNING, string.Format("Channel \"{0}\" does not contain unsubscribed user \"{1}\".", text, text2));
				}
			}
			else if (this.DebugOut >= DebugLevel.WARNING)
			{
				this.listener.DebugReturn(DebugLevel.WARNING, string.Format("Channel \"{0}\" not found for incoming UserUnsubscribed (\"{1}\") event.", text, text2));
			}
			this.listener.OnUserUnsubscribed(text, text2);
		}

		// Token: 0x0600007C RID: 124 RVA: 0x0000425C File Offset: 0x0000245C
		private void HandleUserSubscribedEvent(EventData eventData)
		{
			string text = eventData.Parameters[1] as string;
			string text2 = eventData.Parameters[225] as string;
			ChatChannel chatChannel;
			if (this.PublicChannels.TryGetValue(text, out chatChannel))
			{
				if (!chatChannel.PublishSubscribers && this.DebugOut >= DebugLevel.WARNING)
				{
					this.listener.DebugReturn(DebugLevel.WARNING, string.Format("Channel \"{0}\" for incoming UserSubscribed (\"{1}\") event does not have PublishSubscribers enabled.", text, text2));
				}
				if (!chatChannel.AddSubscriber(text2))
				{
					if (this.DebugOut >= DebugLevel.WARNING)
					{
						this.listener.DebugReturn(DebugLevel.WARNING, string.Format("Channel \"{0}\" already contains newly subscribed user \"{1}\".", text, text2));
					}
				}
				else if (chatChannel.MaxSubscribers > 0 && chatChannel.Subscribers.Count > chatChannel.MaxSubscribers && this.DebugOut >= DebugLevel.WARNING)
				{
					this.listener.DebugReturn(DebugLevel.WARNING, string.Format("Channel \"{0}\"'s MaxSubscribers exceeded. count={1} > MaxSubscribers={2}.", text, chatChannel.Subscribers.Count, chatChannel.MaxSubscribers));
				}
			}
			else if (this.DebugOut >= DebugLevel.WARNING)
			{
				this.listener.DebugReturn(DebugLevel.WARNING, string.Format("Channel \"{0}\" not found for incoming UserSubscribed (\"{1}\") event.", text, text2));
			}
			this.listener.OnUserSubscribed(text, text2);
		}

		// Token: 0x0600007D RID: 125 RVA: 0x00004384 File Offset: 0x00002584
		public bool Subscribe(string channel, int lastMsgId = 0, int messagesFromHistory = -1, ChannelCreationOptions creationOptions = null)
		{
			if (creationOptions == null)
			{
				creationOptions = ChannelCreationOptions.Default;
			}
			int maxSubscribers = creationOptions.MaxSubscribers;
			bool publishSubscribers = creationOptions.PublishSubscribers;
			if (maxSubscribers < 0)
			{
				if (this.DebugOut >= DebugLevel.ERROR)
				{
					this.listener.DebugReturn(DebugLevel.ERROR, "Cannot set MaxSubscribers < 0.");
				}
				return false;
			}
			if (lastMsgId < 0)
			{
				if (this.DebugOut >= DebugLevel.ERROR)
				{
					this.listener.DebugReturn(DebugLevel.ERROR, "lastMsgId cannot be < 0.");
				}
				return false;
			}
			if (messagesFromHistory < -1)
			{
				if (this.DebugOut >= DebugLevel.WARNING)
				{
					this.listener.DebugReturn(DebugLevel.WARNING, "messagesFromHistory < -1, setting it to -1");
				}
				messagesFromHistory = -1;
			}
			if (lastMsgId > 0 && messagesFromHistory == 0)
			{
				if (this.DebugOut >= DebugLevel.WARNING)
				{
					this.listener.DebugReturn(DebugLevel.WARNING, "lastMsgId will be ignored because messagesFromHistory == 0");
				}
				lastMsgId = 0;
			}
			Dictionary<object, object> dictionary = null;
			if (publishSubscribers)
			{
				if (maxSubscribers > 100)
				{
					if (this.DebugOut >= DebugLevel.ERROR)
					{
						this.listener.DebugReturn(DebugLevel.ERROR, string.Format("Cannot set MaxSubscribers > {0} when PublishSubscribers == true.", 100));
					}
					return false;
				}
				dictionary = new Dictionary<object, object>();
				dictionary[254] = true;
			}
			if (maxSubscribers > 0)
			{
				if (dictionary == null)
				{
					dictionary = new Dictionary<object, object>();
				}
				dictionary[byte.MaxValue] = maxSubscribers;
			}
			Dictionary<byte, object> dictionary2 = new Dictionary<byte, object> { 
			{
				0,
				new string[] { channel }
			} };
			if (messagesFromHistory != 0)
			{
				dictionary2.Add(14, messagesFromHistory);
			}
			if (lastMsgId > 0)
			{
				dictionary2.Add(9, new int[] { lastMsgId });
			}
			if (dictionary != null && dictionary.Count > 0)
			{
				dictionary2.Add(22, dictionary);
			}
			return this.chatPeer.SendOperation(0, dictionary2, SendOptions.SendReliable);
		}

		// Token: 0x04000029 RID: 41
		private const int FriendRequestListMax = 1024;

		// Token: 0x0400002A RID: 42
		public const int DefaultMaxSubscribers = 100;

		// Token: 0x0400002B RID: 43
		private const byte HttpForwardWebFlag = 1;

		// Token: 0x0400002F RID: 47
		private string chatRegion = "EU";

		// Token: 0x04000030 RID: 48
		public string ProxyServerAddress;

		// Token: 0x04000036 RID: 54
		public int MessageLimit;

		// Token: 0x04000037 RID: 55
		public int PrivateChatHistoryLength = -1;

		// Token: 0x04000038 RID: 56
		public readonly Dictionary<string, ChatChannel> PublicChannels;

		// Token: 0x04000039 RID: 57
		public readonly Dictionary<string, ChatChannel> PrivateChannels;

		// Token: 0x0400003A RID: 58
		private readonly HashSet<string> PublicChannelsUnsubscribing;

		// Token: 0x0400003B RID: 59
		private readonly IChatClientListener listener;

		// Token: 0x0400003C RID: 60
		public ChatPeer chatPeer;

		// Token: 0x0400003D RID: 61
		private const string ChatAppName = "chat";

		// Token: 0x0400003E RID: 62
		private bool didAuthenticate;

		// Token: 0x0400003F RID: 63
		private int? statusToSetWhenConnected;

		// Token: 0x04000040 RID: 64
		private object messageToSetWhenConnected;

		// Token: 0x04000041 RID: 65
		private int msDeltaForServiceCalls = 50;

		// Token: 0x04000042 RID: 66
		private int msTimestampOfLastServiceCall;
	}
}
