using System;
using System.Collections.Generic;
using System.Linq;
using Controllers;
using Kitchen.NetworkSupport;
using Platforms;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x0200055B RID: 1371
	public class NetworkRouter : IViewRouter, ILiveness, ILateUpdateRouter
	{
		// Token: 0x1400000B RID: 11
		// (add) Token: 0x0600103E RID: 4158 RVA: 0x00043E28 File Offset: 0x00042028
		// (remove) Token: 0x0600103F RID: 4159 RVA: 0x00043E60 File Offset: 0x00042060
		public event Action OnRequestReconnection = delegate
		{
		};

		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x06001040 RID: 4160 RVA: 0x00043E95 File Offset: 0x00042095
		public bool HasTransports
		{
			get
			{
				return this.Transports.Any<INetworkTransport>();
			}
		}

		// Token: 0x06001041 RID: 4161 RVA: 0x00043EA4 File Offset: 0x000420A4
		public NetworkRouter(List<INetworkTransport> transports, IViewRouter pass_to, INetworkSerializer<List<INetworkData>> serializer)
		{
			this.Transports = new List<INetworkTransport>();
			this.PassTo = pass_to;
			this.Serializer = serializer;
			this.AddNewTransports(transports);
		}

		// Token: 0x06001042 RID: 4162 RVA: 0x00043F30 File Offset: 0x00042130
		public void AddNewTransports(List<INetworkTransport> transports)
		{
			this.Transports.AddRange(transports);
			using (List<INetworkTransport>.Enumerator enumerator = transports.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					INetworkTransport transport = enumerator.Current;
					transport.OnReceive += delegate(INetworkTarget target, byte[] bytes)
					{
						this.OnReceive(transport, target, bytes);
					};
					this.Liveness.Add(transport);
				}
			}
		}

		// Token: 0x06001043 RID: 4163 RVA: 0x00043FC0 File Offset: 0x000421C0
		public void RemoveTransports()
		{
			foreach (INetworkTransport networkTransport in this.Transports)
			{
				try
				{
					networkTransport.Dispose();
				}
				catch (Exception ex)
				{
					EventLog.Networking.Report<NetworkEvent>(NetworkEvent.ErrorWhileRemovingTransports, ex);
				}
			}
			this.Transports.Clear();
		}

		// Token: 0x06001044 RID: 4164 RVA: 0x0004403C File Offset: 0x0004223C
		public void Update()
		{
			if (!this.IsValid)
			{
				return;
			}
			for (int i = this.SeenTargets.Count - 1; i >= 0; i--)
			{
				this.CheckForDisconnectedClient(this.SeenTargets[i]);
			}
			this.IsInNetworkedMode = Session.NetworkedPlayState.IsNetworked();
			foreach (INetworkTransport networkTransport in this.Transports)
			{
				bool shouldBeActive = networkTransport.ShouldBeActive;
				if (!shouldBeActive || !this.IsInNetworkedMode)
				{
					networkTransport.RequestSuspend();
				}
				if (shouldBeActive && this.IsInNetworkedMode)
				{
					networkTransport.RequestUnsuspend();
				}
				if (shouldBeActive && this.IsInNetworkedMode)
				{
					networkTransport.Update();
				}
			}
		}

		// Token: 0x06001045 RID: 4165 RVA: 0x00044104 File Offset: 0x00042304
		public void LateUpdate()
		{
			if (!this.IsValid || !this.IsInNetworkedMode)
			{
				return;
			}
			this.TimeSinceLastSend += Time.unscaledDeltaTime;
			if (this.TimeSinceLastSend > 0.02f)
			{
				this.TimeSinceLastSend -= 0.02f;
				this.TimeSinceLastSend = Mathf.Clamp(this.TimeSinceLastSend, 0f, 0.06f);
				this.SendPendingMessages();
			}
		}

		// Token: 0x06001046 RID: 4166 RVA: 0x00044174 File Offset: 0x00042374
		public void BroadcastUpdate<T>(ViewIdentifier id, T data, MessageType type = MessageType.ViewUpdate) where T : IViewData
		{
			if (!this.IsValid || !this.IsInNetworkedMode)
			{
				return;
			}
			this.PendingMessages.Add(new EntityUpdate
			{
				Identifier = id,
				Data = data,
				Type = type
			});
		}

		// Token: 0x06001047 RID: 4167 RVA: 0x000441C8 File Offset: 0x000423C8
		public void BroadcastCommand<T>(T update) where T : ICommandUpdate
		{
			if (!this.IsValid || !this.IsInNetworkedMode)
			{
				return;
			}
			this.PendingMessages.Add(new CommandUpdate
			{
				Command = update
			});
		}

		// Token: 0x06001048 RID: 4168 RVA: 0x0004420C File Offset: 0x0004240C
		public void Dispose()
		{
			this.PendingMessages.Clear();
			this.BroadcastCommand<ControlCommand>(new ControlCommand
			{
				SourceIdentifier = InputSourceIdentifier.Identifier,
				Type = CommandType.Disconnecting
			});
			this.SendPendingMessages();
			foreach (INetworkTransport networkTransport in this.Transports)
			{
				try
				{
					this.Liveness.Remove(networkTransport);
					networkTransport.Dispose();
				}
				catch (Exception ex)
				{
					EventLog.Networking.Report<NetworkEvent>(NetworkEvent.ErrorWhileDisposingRouter, ex);
				}
			}
			this.Transports.Clear();
		}

		// Token: 0x06001049 RID: 4169 RVA: 0x000442C8 File Offset: 0x000424C8
		public void StartServer(bool networked)
		{
			this.RefreshLiveness();
			this.IsInNetworkedMode = networked;
			foreach (INetworkTransport networkTransport in this.Transports)
			{
				networkTransport.RequestStartServer();
			}
		}

		// Token: 0x0600104A RID: 4170 RVA: 0x00044328 File Offset: 0x00042528
		public void JoinServer(INetworkTarget target)
		{
			this.RefreshLiveness();
			this.IsInNetworkedMode = true;
			using (List<INetworkTransport>.Enumerator enumerator = this.Transports.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.RequestJoinServer(target))
					{
						break;
					}
				}
			}
		}

		// Token: 0x0600104B RID: 4171 RVA: 0x0004438C File Offset: 0x0004258C
		public NetworkInviteData GetInviteData()
		{
			NetworkInviteData networkInviteData = default(NetworkInviteData);
			bool flag = false;
			foreach (INetworkTransport networkTransport in this.Transports)
			{
				networkTransport.SupplyInviteData(ref networkInviteData);
				flag |= networkTransport.IsHosting;
			}
			if (flag)
			{
				networkInviteData.Identifier = InputSourceIdentifier.Identifier.ToString();
			}
			else
			{
				networkInviteData.Identifier = Session.HostIdentifier.ToString();
			}
			return networkInviteData;
		}

		// Token: 0x0600104C RID: 4172 RVA: 0x00044430 File Offset: 0x00042630
		public bool IsConnectedTo(INetworkTarget target)
		{
			using (List<INetworkTransport>.Enumerator enumerator = this.Transports.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.IsTargetConnected(target))
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x0600104D RID: 4173 RVA: 0x0004448C File Offset: 0x0004268C
		public void GetConnectedPlayers(ref List<NetworkTargetDescription> users)
		{
			foreach (INetworkTransport networkTransport in this.Transports)
			{
				networkTransport.GetConnectedPlayers(ref users);
			}
		}

		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x0600104E RID: 4174 RVA: 0x000444E0 File Offset: 0x000426E0
		public bool IsLive
		{
			get
			{
				return this.Liveness.IsLive;
			}
		}

		// Token: 0x170000CA RID: 202
		// (get) Token: 0x0600104F RID: 4175 RVA: 0x000444ED File Offset: 0x000426ED
		public bool IsGoodQuality
		{
			get
			{
				return this.Liveness.IsGoodQuality;
			}
		}

		// Token: 0x06001050 RID: 4176 RVA: 0x000444FA File Offset: 0x000426FA
		public void RefreshLiveness()
		{
			this.Liveness.RefreshLiveness();
		}

		// Token: 0x06001051 RID: 4177 RVA: 0x00044508 File Offset: 0x00042708
		public bool IsActivelyInSession()
		{
			foreach (INetworkTransport networkTransport in this.Transports)
			{
				if (networkTransport.ConnectionStatus == TransportConnectionStatus.ActiveClient)
				{
					return true;
				}
				if (networkTransport.ConnectionStatus == TransportConnectionStatus.ActiveHosting)
				{
					return true;
				}
			}
			return true;
		}

		// Token: 0x06001052 RID: 4178 RVA: 0x00044574 File Offset: 0x00042774
		private bool GetReadyTransports(ref HashSet<INetworkTransport> transports)
		{
			transports.Clear();
			if (this.IsInNetworkedMode)
			{
				foreach (INetworkTransport networkTransport in this.Transports)
				{
					if (networkTransport.SendStatus == TransportSendStatus.Ready)
					{
						this.ReadyTransports.Add(networkTransport);
					}
				}
			}
			return transports.Count > 0;
		}

		// Token: 0x06001053 RID: 4179 RVA: 0x000445F0 File Offset: 0x000427F0
		private void RemoveClient(INetworkTarget target, SourceIdentifier identifier)
		{
			this.SeenTargets.Remove(target);
			foreach (INetworkTransport networkTransport in this.Transports)
			{
				if (networkTransport.SendStatus == TransportSendStatus.Ready)
				{
					networkTransport.RequestKickUser(target);
				}
			}
			this.PassTo.BroadcastCommand<ControlCommand>(new ControlCommand
			{
				SourceIdentifier = identifier,
				Type = CommandType.Disconnecting
			});
		}

		// Token: 0x06001054 RID: 4180 RVA: 0x00044680 File Offset: 0x00042880
		private void SendPendingMessages()
		{
			foreach (SourceIdentifier sourceIdentifier in Session.KickRequests)
			{
				NetworkPeerInformation networkPeerInformation;
				if (Session.GetPeerInfo(sourceIdentifier, out networkPeerInformation))
				{
					EventLog.Networking.Report<NetworkEvent>(NetworkEvent.RouterClientBeingKicked, sourceIdentifier.ToString());
					this.RemoveClient(networkPeerInformation.Target, sourceIdentifier);
				}
			}
			Session.KickRequests.Clear();
			this.ReadyTransports.Clear();
			if (Time.realtimeSinceStartup - this.LastTransmitTime > 5f)
			{
				this.PendingMessages.Add(new CommandUpdate
				{
					Command = new ControlCommand
					{
						Type = CommandType.KeepAlive,
						SourceIdentifier = InputSourceIdentifier.Identifier
					}
				});
			}
			if (this.PendingMessages.Count == 0)
			{
				return;
			}
			if (!this.GetReadyTransports(ref this.ReadyTransports))
			{
				this.PendingMessages.Clear();
				return;
			}
			this.LastTransmitTime = Time.realtimeSinceStartup;
			List<INetworkData> list = this.PendingMessages.RollUpMessages();
			byte[] array = this.Serializer.Serialize(list);
			if (array.Length <= 2000 || PlatformSettings.LargeMessageBehaviour == LargeMessageBehaviour.SendAsOne)
			{
				if (array.Length > 2000)
				{
					EventLog.Networking.Report<NetworkEvent>(NetworkEvent.SendingLargePacket, string.Format("{0} messages, {1} bytes", list.Count, array.Length));
				}
				StatTracker.Main.Report<float, float>(StatType.NetworkSerialisationSize, this.LastTransmitTime, (float)array.Length);
				foreach (INetworkTransport networkTransport in this.ReadyTransports)
				{
					TransportSendResult transportSendResult = networkTransport.Send(array);
					if (transportSendResult != TransportSendResult.Success)
					{
						Debug.LogWarning(string.Format("{0} failed to send with error {1}", networkTransport, transportSendResult));
					}
				}
				this.PendingMessages.Clear();
				return;
			}
			switch (PlatformSettings.LargeMessageBehaviour)
			{
			case LargeMessageBehaviour.SplitIntoFewPackets:
				this.SendMessageListInParts(list, delegate(byte[] data)
				{
					foreach (INetworkTransport networkTransport3 in this.ReadyTransports)
					{
						TransportSendResult transportSendResult3 = networkTransport3.Send(data);
						if (transportSendResult3 != TransportSendResult.Success)
						{
							Debug.LogWarning(string.Format("{0} failed to send with error {1}", networkTransport3, transportSendResult3));
						}
						EventLog.Networking.Report<NetworkEvent>(NetworkEvent.SendingPartialPacket, data.Length);
					}
				}, false);
				this.PendingMessages.Clear();
				return;
			case LargeMessageBehaviour.SplitIntoManyPackets:
			{
				EventLog.Networking.Report<NetworkEvent>(NetworkEvent.SendingPacketsIndividually, string.Format("{0} bytes splitting into {1} packets", array.Length, list.Count));
				List<INetworkData> list2 = new List<INetworkData>();
				foreach (INetworkData networkData in list)
				{
					list2.Clear();
					list2.Add(networkData);
					array = this.Serializer.Serialize(list2);
					foreach (INetworkTransport networkTransport2 in this.ReadyTransports)
					{
						TransportSendResult transportSendResult2 = networkTransport2.Send(array);
						if (transportSendResult2 != TransportSendResult.Success)
						{
							Debug.LogWarning(string.Format("{0} failed to send with error {1}", networkTransport2, transportSendResult2));
						}
					}
				}
				this.PendingMessages.Clear();
				return;
			}
			case LargeMessageBehaviour.SplitOverFrames:
			{
				list = this.PendingMessages.GetAllMessages();
				int num = this.SendMessageListInParts(list, delegate(byte[] data)
				{
					foreach (INetworkTransport networkTransport4 in this.ReadyTransports)
					{
						TransportSendResult transportSendResult4 = networkTransport4.Send(data);
						if (transportSendResult4 != TransportSendResult.Success)
						{
							Debug.LogWarning(string.Format("{0} failed to send with error {1}", networkTransport4, transportSendResult4));
						}
						EventLog.Networking.Report<NetworkEvent>(NetworkEvent.SendingPartialPacket, data.Length);
					}
				}, true);
				EventLog.Networking.Report<NetworkEvent>(NetworkEvent.SentPartialPacketList, string.Format("Sent {0} of {1}", num, list.Count));
				this.PendingMessages.RemoveCount(num);
				return;
			}
			default:
				return;
			}
		}

		// Token: 0x06001055 RID: 4181 RVA: 0x00044A14 File Offset: 0x00042C14
		private int SendMessageListInParts(List<INetworkData> data, Action<byte[]> send, bool limit_to_one_part = false)
		{
			List<INetworkData> list = new List<INetworkData>();
			int num = 0;
			bool flag = false;
			List<INetworkData> list2 = new List<INetworkData>();
			for (int i = 0; i < data.Count; i++)
			{
				INetworkData networkData = data[i];
				if (limit_to_one_part && flag)
				{
					return i;
				}
				list2.Clear();
				list2.Add(networkData);
				byte[] array = this.Serializer.Serialize(list2);
				int num2 = array.Length;
				if (num2 > 2000)
				{
					byte[] array2 = this.Serializer.Serialize(list);
					send(array2);
					num = 0;
					list.Clear();
					send(array);
					flag = true;
				}
				else
				{
					list.Add(networkData);
					num += num2;
					if (num > 2000)
					{
						byte[] array3 = this.Serializer.Serialize(list);
						send(array3);
						num = 0;
						list.Clear();
						flag = true;
					}
				}
			}
			return data.Count;
		}

		// Token: 0x06001056 RID: 4182 RVA: 0x00044AF0 File Offset: 0x00042CF0
		private bool CheckForDisconnectedClient(INetworkTarget source)
		{
			using (List<INetworkTransport>.Enumerator enumerator = this.Transports.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.IsTargetConnected(source))
					{
						return false;
					}
				}
			}
			EventLog.Networking.Report<NetworkEvent>(NetworkEvent.RouterClientNotFoundInTransports, source.ToString());
			this.SeenTargets.Remove(source);
			return true;
		}

		// Token: 0x06001057 RID: 4183 RVA: 0x00044B6C File Offset: 0x00042D6C
		private void CheckForNewClient(INetworkTarget source)
		{
			foreach (INetworkTarget networkTarget in this.SeenTargets)
			{
				if (source.IsEquivalent(networkTarget))
				{
					return;
				}
			}
			EventLog.Networking.Report<NetworkEvent>(NetworkEvent.RouterNewClientSeen, string.Format("{0} not one of {1} seen", source, this.SeenTargets.Count));
			this.SeenTargets.Add(source);
			this.PassTo.BroadcastCommand<ControlCommand>(new ControlCommand
			{
				SourceIdentifier = InputSourceIdentifier.Identifier,
				Type = CommandType.RequestFullRefresh
			});
		}

		// Token: 0x06001058 RID: 4184 RVA: 0x00044C20 File Offset: 0x00042E20
		private void UpdatePeerInformation(INetworkTransport transport, INetworkTarget source, CommandUpdate update)
		{
			Session.SetPeerInfo(update.Command.SourceIdentifier, source, delegate
			{
				NetworkPeerInformation networkPeerInformation = new NetworkPeerInformation
				{
					Name = transport.GetTargetName(source),
					Connection = transport.ConnectionType,
					Target = source
				};
				EventLog.Networking.Report<NetworkEvent>(NetworkEvent.PeerInfo, string.Format("{0} => {1} ({2})", update.Command.SourceIdentifier, networkPeerInformation.Name, networkPeerInformation.Target));
				return networkPeerInformation;
			});
		}

		// Token: 0x06001059 RID: 4185 RVA: 0x00044C70 File Offset: 0x00042E70
		private void OnReceive(INetworkTransport transport, INetworkTarget source, byte[] data)
		{
			if (!this.IsValid || !this.IsInNetworkedMode)
			{
				return;
			}
			if (this.PassTo == null)
			{
				return;
			}
			this.CheckForNewClient(source);
			List<INetworkData> list = null;
			try
			{
				list = this.Serializer.Deserialize(data);
			}
			catch (Exception ex)
			{
				Debug.LogError(string.Format("Failed to deserialise message of length {0}", data.Length));
				Debug.LogError(ex);
				if (transport.IsHosting)
				{
					Debug.LogError(string.Format("Bad message received from {0}", source));
				}
				else
				{
					Debug.LogError(string.Format("Reconnecting to server {0}", source));
					this.OnRequestReconnection();
					this.IsValid = false;
				}
			}
			if (list == null)
			{
				return;
			}
			foreach (INetworkData networkData in list)
			{
				if (networkData is EntityUpdate)
				{
					EntityUpdate entityUpdate = (EntityUpdate)networkData;
					this.PassTo.BroadcastUpdate<IViewData>(entityUpdate.Identifier, entityUpdate.Data, entityUpdate.Type);
				}
				if (networkData is CommandUpdate)
				{
					CommandUpdate commandUpdate = (CommandUpdate)networkData;
					if (commandUpdate.Command.SourceIdentifier == InputSourceIdentifier.Identifier)
					{
						Debug.LogError("Own message received");
					}
					this.UpdatePeerInformation(transport, source, commandUpdate);
					if (!transport.IsHosting && commandUpdate.Command.SourceIdentifier != 0)
					{
						Session.HostIdentifier = commandUpdate.Command.SourceIdentifier;
					}
					this.PassTo.BroadcastCommand<ICommandUpdate>(commandUpdate.Command);
				}
			}
		}

		// Token: 0x04000DB0 RID: 3504
		private const float PacketSendInterval = 0.02f;

		// Token: 0x04000DB1 RID: 3505
		public const int MaxPacketSize = 2000;

		// Token: 0x04000DB2 RID: 3506
		private float TimeSinceLastSend;

		// Token: 0x04000DB4 RID: 3508
		private bool IsInNetworkedMode;

		// Token: 0x04000DB5 RID: 3509
		public bool IsValid = true;

		// Token: 0x04000DB6 RID: 3510
		public List<INetworkTransport> Transports;

		// Token: 0x04000DB7 RID: 3511
		private INetworkSerializer<List<INetworkData>> Serializer;

		// Token: 0x04000DB8 RID: 3512
		private IViewRouter PassTo;

		// Token: 0x04000DB9 RID: 3513
		private MessageQueue PendingMessages = new MessageQueue();

		// Token: 0x04000DBA RID: 3514
		private float LastTransmitTime;

		// Token: 0x04000DBB RID: 3515
		private List<INetworkTarget> SeenTargets = new List<INetworkTarget>();

		// Token: 0x04000DBC RID: 3516
		private readonly NestedNetworkLiveness Liveness = new NestedNetworkLiveness();

		// Token: 0x04000DBD RID: 3517
		private HashSet<INetworkTransport> ReadyTransports = new HashSet<INetworkTransport>();
	}
}
