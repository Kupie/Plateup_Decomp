using System;
using System.Collections.Generic;
using System.Diagnostics;
using ExitGames.Client.Photon;

namespace Photon.Chat
{
	// Token: 0x02000011 RID: 17
	public class ChatPeer : PhotonPeer
	{
		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000081 RID: 129 RVA: 0x00004524 File Offset: 0x00002724
		public string NameServerAddress
		{
			get
			{
				return this.GetNameServerAddress();
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000082 RID: 130 RVA: 0x0000452C File Offset: 0x0000272C
		internal virtual bool IsProtocolSecure
		{
			get
			{
				return base.UsedProtocol == ConnectionProtocol.WebSocketSecure;
			}
		}

		// Token: 0x06000083 RID: 131 RVA: 0x00004537 File Offset: 0x00002737
		public ChatPeer(IPhotonPeerListener listener, ConnectionProtocol protocol)
			: base(listener, protocol)
		{
			this.ConfigUnitySockets();
		}

		// Token: 0x06000084 RID: 132 RVA: 0x00004554 File Offset: 0x00002754
		[Conditional("SUPPORTED_UNITY")]
		private void ConfigUnitySockets()
		{
			Type type = Type.GetType("ExitGames.Client.Photon.SocketWebTcp, PhotonWebSocket", false);
			if (type == null)
			{
				type = Type.GetType("ExitGames.Client.Photon.SocketWebTcp, Assembly-CSharp-firstpass", false);
			}
			if (type == null)
			{
				type = Type.GetType("ExitGames.Client.Photon.SocketWebTcp, Assembly-CSharp", false);
			}
			if (type != null)
			{
				this.SocketImplementationConfig[ConnectionProtocol.WebSocket] = type;
				this.SocketImplementationConfig[ConnectionProtocol.WebSocketSecure] = type;
			}
			this.SocketImplementationConfig[ConnectionProtocol.Udp] = typeof(SocketUdpAsync);
			this.SocketImplementationConfig[ConnectionProtocol.Tcp] = typeof(SocketTcpAsync);
		}

		// Token: 0x06000085 RID: 133 RVA: 0x000045E8 File Offset: 0x000027E8
		private string GetNameServerAddress()
		{
			int num = 0;
			ChatPeer.ProtocolToNameServerPort.TryGetValue(base.TransportProtocol, out num);
			if (this.NameServerPortOverride != 0)
			{
				base.Listener.DebugReturn(DebugLevel.INFO, string.Format("Using NameServerPortInAppSettings as port for Name Server: {0}", this.NameServerPortOverride));
				num = (int)this.NameServerPortOverride;
			}
			switch (base.TransportProtocol)
			{
			case ConnectionProtocol.Udp:
			case ConnectionProtocol.Tcp:
				return string.Format("{0}:{1}", this.NameServerHost, num);
			case ConnectionProtocol.WebSocket:
				return string.Format("ws://{0}:{1}", this.NameServerHost, num);
			case ConnectionProtocol.WebSocketSecure:
				return string.Format("wss://{0}:{1}", this.NameServerHost, num);
			}
			throw new ArgumentOutOfRangeException();
		}

		// Token: 0x06000086 RID: 134 RVA: 0x000046AC File Offset: 0x000028AC
		public bool AuthenticateOnNameServer(string appId, string appVersion, string region, AuthenticationValues authValues)
		{
			if (this.DebugOut >= DebugLevel.INFO)
			{
				base.Listener.DebugReturn(DebugLevel.INFO, "OpAuthenticate()");
			}
			Dictionary<byte, object> dictionary = new Dictionary<byte, object>();
			dictionary[220] = appVersion;
			dictionary[224] = appId;
			dictionary[210] = region;
			if (authValues != null)
			{
				if (!string.IsNullOrEmpty(authValues.UserId))
				{
					dictionary[225] = authValues.UserId;
				}
				if (authValues.AuthType != CustomAuthenticationType.None)
				{
					dictionary[217] = (byte)authValues.AuthType;
					if (authValues.Token != null)
					{
						dictionary[221] = authValues.Token;
					}
					else
					{
						if (!string.IsNullOrEmpty(authValues.AuthGetParameters))
						{
							dictionary[216] = authValues.AuthGetParameters;
						}
						if (authValues.AuthPostData != null)
						{
							dictionary[214] = authValues.AuthPostData;
						}
					}
				}
			}
			return this.SendOperation(230, dictionary, new SendOptions
			{
				Reliability = true,
				Encrypt = base.IsEncryptionAvailable
			});
		}

		// Token: 0x04000081 RID: 129
		public string NameServerHost = "ns.photonengine.io";

		// Token: 0x04000082 RID: 130
		private static readonly Dictionary<ConnectionProtocol, int> ProtocolToNameServerPort = new Dictionary<ConnectionProtocol, int>
		{
			{
				ConnectionProtocol.Udp,
				5058
			},
			{
				ConnectionProtocol.Tcp,
				4533
			},
			{
				ConnectionProtocol.WebSocket,
				80
			},
			{
				ConnectionProtocol.WebSocketSecure,
				443
			}
		};

		// Token: 0x04000083 RID: 131
		public ushort NameServerPortOverride;
	}
}
