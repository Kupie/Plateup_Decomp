using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Kitchen.NetworkSupport;
using Platforms;
using UnityEngine;
using Utility;

namespace Kitchen.Transports
{
	// Token: 0x0200002D RID: 45
	public abstract class LobbyNetworkTransport<TTarget, TLobby> : BaseNetworkTransport<TTarget, TLobby> where TTarget : INetworkTarget
	{
		// Token: 0x060000C9 RID: 201 RVA: 0x0000386E File Offset: 0x00001A6E
		public LobbyNetworkTransport(JoinCode join_code)
		{
			this.LobbyJoinCode = join_code;
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x060000CA RID: 202 RVA: 0x0000389E File Offset: 0x00001A9E
		// (set) Token: 0x060000CB RID: 203 RVA: 0x000038A6 File Offset: 0x00001AA6
		public TLobby CurrentLobby { get; protected set; }

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x060000CC RID: 204 RVA: 0x000038B0 File Offset: 0x00001AB0
		public LobbyTransportStatus LobbyStatus
		{
			get
			{
				if (this.IntendedConnectionTarget == null || !this.IntendedConnectionTarget.IsValid)
				{
					return LobbyTransportStatus.Unstarted;
				}
				if (this.IsValidLobby(this.CurrentLobby) && this.IsNetworkTargetResolved(this.IntendedConnectionTarget) && this.IsEquivalent(this.IntendedConnectionTarget, this.CurrentLobby) && this.Service.IsInLobby(this.CurrentLobby))
				{
					return LobbyTransportStatus.Ready;
				}
				if (this.CurrentLobby != null && this.IsValidLobby(this.CurrentLobby))
				{
					return LobbyTransportStatus.Disconnecting;
				}
				return LobbyTransportStatus.Connecting;
			}
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x060000CD RID: 205 RVA: 0x00003942 File Offset: 0x00001B42
		public override bool IsHosting
		{
			get
			{
				return this.IsEquivalent(this.Service.Me, this.CurrentLobby);
			}
		}

		// Token: 0x060000CE RID: 206
		protected abstract bool IsEquivalent(TTarget target, TLobby lobby);

		// Token: 0x060000CF RID: 207
		protected abstract string GetTargetName(TTarget target);

		// Token: 0x060000D0 RID: 208
		protected abstract bool IsValidLobby(TLobby lobby);

		// Token: 0x060000D1 RID: 209
		public abstract TTarget GetTargetForLobby(TLobby lobby);

		// Token: 0x060000D2 RID: 210 RVA: 0x0000395C File Offset: 0x00001B5C
		public override bool RequestJoinServer(INetworkTarget target)
		{
			if (!(target is TTarget))
			{
				return false;
			}
			TTarget ttarget = (TTarget)((object)target);
			if (target == null)
			{
				return false;
			}
			EventLog.Networking.Report<NetworkEvent>(NetworkEvent.TransportReceiveJoinRequest, target.ToString());
			this.Service.ShouldConnect = true;
			this.IntendedConnectionTarget = ttarget;
			this.RemainingRetries = 3;
			return true;
		}

		// Token: 0x060000D3 RID: 211 RVA: 0x000039AE File Offset: 0x00001BAE
		public override void RequestStartServer()
		{
			EventLog.Networking.Report<NetworkEvent>(NetworkEvent.TransportReceiveHostRequest);
			this.IntendedConnectionTarget = this.Service.Me;
			this.RemainingRetries = 3;
		}

		// Token: 0x060000D4 RID: 212 RVA: 0x000039D4 File Offset: 0x00001BD4
		public override void RequestDisconnect()
		{
			try
			{
				if (this.IntendedConnectionTarget != null)
				{
					EventLog.Networking.Report<NetworkEvent>(NetworkEvent.TransportReceiveDisconnectRequest, this.IntendedConnectionTarget.ToString());
				}
				this.LeaveLobby();
			}
			catch (Exception ex)
			{
				EventLog.Networking.Report<NetworkEvent>(NetworkEvent.ErrorWhileDisconnecting, ex);
			}
			this.IntendedConnectionTarget = default(TTarget);
		}

		// Token: 0x060000D5 RID: 213 RVA: 0x00003A40 File Offset: 0x00001C40
		public override void RequestSuspend()
		{
			if (this.SuspendedConnectionTarget != null && this.SuspendedConnectionTarget.IsValid)
			{
				return;
			}
			try
			{
				this.LeaveLobby();
			}
			catch (Exception ex)
			{
				EventLog.Networking.Report<NetworkEvent>(NetworkEvent.ErrorWhileSuspending, ex);
			}
			this.SuspendedConnectionTarget = this.IntendedConnectionTarget;
			this.IntendedConnectionTarget = default(TTarget);
		}

		// Token: 0x060000D6 RID: 214 RVA: 0x00003AB0 File Offset: 0x00001CB0
		public override void RequestUnsuspend()
		{
			if (this.SuspendedConnectionTarget == null || !this.SuspendedConnectionTarget.IsValid)
			{
				return;
			}
			this.IntendedConnectionTarget = this.SuspendedConnectionTarget;
			this.RemainingRetries = 3;
			this.SuspendedConnectionTarget = default(TTarget);
		}

		// Token: 0x060000D7 RID: 215 RVA: 0x00003B00 File Offset: 0x00001D00
		public override void RequestKickUser(INetworkTarget target)
		{
			EventLog.Networking.Report<NetworkEvent>(NetworkEvent.TransportReceiveKickRequest, target.ToString());
			if (target is TTarget)
			{
				TTarget ttarget = (TTarget)((object)target);
				this.SendToClient(ttarget, LobbyNetworkTransport<TTarget, TLobby>.KickMessage);
				this.Service.KickFromLobby(this.CurrentLobby, ttarget);
				this.KickedMembers.Add(ttarget);
			}
		}

		// Token: 0x060000D8 RID: 216 RVA: 0x00003B5C File Offset: 0x00001D5C
		public override void RequestBanUser(INetworkTarget target)
		{
			EventLog.Networking.Report<NetworkEvent>(NetworkEvent.TransportReceiveBanRequest, target.ToString());
			if (target is TTarget)
			{
				TTarget ttarget = (TTarget)((object)target);
				this.SendToClient(ttarget, LobbyNetworkTransport<TTarget, TLobby>.KickMessage);
				this.BannedMembers.Add(ttarget);
			}
		}

		// Token: 0x060000D9 RID: 217 RVA: 0x00003BA4 File Offset: 0x00001DA4
		public override void GetConnectedPlayers(ref List<NetworkTargetDescription> users)
		{
			foreach (TTarget ttarget in this.LobbyMembers)
			{
				users.Add(new NetworkTargetDescription
				{
					Target = ttarget,
					Username = this.GetTargetName(ttarget)
				});
			}
		}

		// Token: 0x060000DA RID: 218 RVA: 0x00003C1C File Offset: 0x00001E1C
		public override void Update()
		{
			base.Update();
			switch (this.LobbyStatus)
			{
			case LobbyTransportStatus.Unstarted:
				if (this.IsValidLobby(this.CurrentLobby))
				{
					this.LeaveLobby();
				}
				return;
			case LobbyTransportStatus.Connecting:
				this.UpdateCurrentTask();
				return;
			case LobbyTransportStatus.Disconnecting:
				this.IntendedConnectionTarget = this.ClearTargetResolution(this.IntendedConnectionTarget);
				this.LeaveLobby();
				return;
			case LobbyTransportStatus.Ready:
				if (this.CurrentTask.Task != null)
				{
					this.CurrentTask.CancellationToken.Cancel();
					this.CurrentTask = default(LobbyNetworkTransport<TTarget, TLobby>.LobbyTask);
				}
				this.UpdatePermissions(false);
				this.UpdateLobbyMembers();
				return;
			default:
				return;
			}
		}

		// Token: 0x060000DB RID: 219 RVA: 0x00003CB8 File Offset: 0x00001EB8
		private void ReportFailure()
		{
			SentryConnector.Report("LobbyNetworkTransport failed");
		}

		// Token: 0x060000DC RID: 220 RVA: 0x00003CC4 File Offset: 0x00001EC4
		protected virtual void UpdateCurrentTask()
		{
			if (this.CurrentTask.Task == null)
			{
				if (this.Service.State != PlatformState.Ready)
				{
					return;
				}
				CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();
				if (!this.IsNetworkTargetResolved(this.IntendedConnectionTarget))
				{
					EventLog.Networking.Report<NetworkEvent>(NetworkEvent.TransportTaskResolveTarget, this.IntendedConnectionTarget.ToString());
					this.CurrentTask = new LobbyNetworkTransport<TTarget, TLobby>.LobbyTask
					{
						Task = this.ResolveIntendedTarget(cancellationTokenSource.Token),
						Target = this.IntendedConnectionTarget,
						CancellationToken = cancellationTokenSource
					};
					return;
				}
				if (this.IntendedConnectionTarget.IsEquivalent(this.Service.Me))
				{
					EventLog.Networking.Report<NetworkEvent>(NetworkEvent.TransportTaskCreateLobby, this.IntendedConnectionTarget.ToString());
					this.CurrentTask = new LobbyNetworkTransport<TTarget, TLobby>.LobbyTask
					{
						Task = this.CreateNewLobby(cancellationTokenSource.Token),
						Target = this.IntendedConnectionTarget,
						CancellationToken = cancellationTokenSource
					};
					return;
				}
				if (this.RemainingRetries < 0)
				{
					EventLog.Networking.Report<NetworkEvent>(NetworkEvent.TransportGivingUpAfterRetries, this.IntendedConnectionTarget.ToString());
					this.ReportFailure();
					this.RequestDisconnect();
					this.Liveness.SetUnlive();
					return;
				}
				this.RemainingRetries--;
				EventLog.Networking.Report<NetworkEvent>(NetworkEvent.TransportTaskJoinLobby, this.IntendedConnectionTarget.ToString());
				this.CurrentTask = new LobbyNetworkTransport<TTarget, TLobby>.LobbyTask
				{
					Task = this.JoinTargetLobby(this.IntendedConnectionTarget, cancellationTokenSource.Token),
					Target = this.IntendedConnectionTarget,
					CancellationToken = cancellationTokenSource
				};
				return;
			}
			else
			{
				if (!this.CurrentTask.Task.IsCompleted)
				{
					if (this.Service.State == PlatformState.Failed)
					{
						EventLog.Networking.Report<NetworkEvent>(NetworkEvent.TransportTaskFail);
						this.CurrentTask.CancellationToken.Cancel();
						this.CurrentTask = default(LobbyNetworkTransport<TTarget, TLobby>.LobbyTask);
					}
					return;
				}
				if (!this.CurrentTask.Task.IsFaulted && !this.CurrentTask.Task.IsCanceled && this.CurrentTask.Task.Result != null)
				{
					this.HandleNewLobby(this.CurrentTask.Task.Result);
				}
				this.CurrentTask.CancellationToken.Cancel();
				this.CurrentTask = default(LobbyNetworkTransport<TTarget, TLobby>.LobbyTask);
				return;
			}
		}

		// Token: 0x060000DD RID: 221 RVA: 0x00002071 File Offset: 0x00000271
		protected virtual bool IsNetworkTargetResolved(TTarget target)
		{
			return true;
		}

		// Token: 0x060000DE RID: 222 RVA: 0x00003F2E File Offset: 0x0000212E
		protected virtual TTarget ClearTargetResolution(TTarget target)
		{
			return target;
		}

		// Token: 0x060000DF RID: 223 RVA: 0x00003F34 File Offset: 0x00002134
		protected virtual void HandleNewLobby(TLobby lobby)
		{
			if (!this.IsValidLobby(lobby))
			{
				return;
			}
			if (!this.IsEquivalent(this.IntendedConnectionTarget, lobby))
			{
				EventLog.Networking.Report<NetworkEvent>(NetworkEvent.TransportJoinedIncorrectLobby, lobby.ToString());
				this.Service.LeaveLobby(lobby);
				return;
			}
			EventLog.Networking.Report<NetworkEvent>(NetworkEvent.TransportJoinedLobby, lobby.ToString());
			this.RemainingRetries = 3;
			this.CurrentLobby = lobby;
			this.UpdatePermissions(false);
			this.UpdateLobbyMembers();
		}

		// Token: 0x060000E0 RID: 224 RVA: 0x00003FB4 File Offset: 0x000021B4
		protected virtual void UpdatePermissions(bool force = false)
		{
			NetworkPermissions currentNetworkPermissions = NetworkHelpers.CurrentNetworkPermissions;
			if (!force && currentNetworkPermissions == this.CurrentNetworkPermissions)
			{
				return;
			}
			this.CurrentNetworkPermissions = currentNetworkPermissions;
			if (this.IsHosting)
			{
				this.Service.SetLobbyPermission(this.CurrentLobby, this.CurrentNetworkPermissions);
			}
		}

		// Token: 0x060000E1 RID: 225 RVA: 0x00003FFC File Offset: 0x000021FC
		public override string GetTargetName(INetworkTarget target)
		{
			if (target is TTarget)
			{
				TTarget ttarget = (TTarget)((object)target);
				return this.GetTargetName(ttarget);
			}
			return "";
		}

		// Token: 0x060000E2 RID: 226 RVA: 0x00004028 File Offset: 0x00002228
		protected virtual async Task<TLobby> JoinTargetLobby(TTarget target, CancellationToken token)
		{
			EventLog.Networking.Report<NetworkEvent>(NetworkEvent.TransportJoiningLobby, target.ToString());
			base.RefreshLiveness();
			this.LeaveLobby();
			while (this.Service.State != PlatformState.Ready)
			{
				await Task.Delay(100, token);
			}
			bool is_me = target.IsEquivalent(this.Service.Me);
			BaseService<TTarget, TLobby>.LobbyCreationResult lobbyCreationResult = await (is_me ? this.Service.CreateNewLobby(this.LobbyJoinCode, token) : this.Service.JoinLobby(target, token));
			base.RefreshLiveness();
			TLobby tlobby;
			if (!lobbyCreationResult.Success)
			{
				EventLog.Networking.Report<NetworkEvent>(is_me ? NetworkEvent.TransportCreateLobbyFailure : NetworkEvent.TransportJoinLobbyFailure);
				if (lobbyCreationResult.AbandonFurtherAttempts)
				{
					this.IntendedConnectionTarget = default(TTarget);
				}
				await Task.Delay(TimeSpan.FromSeconds(1.0), token);
				tlobby = default(TLobby);
			}
			else
			{
				EventLog.Networking.Report<NetworkEvent>(is_me ? NetworkEvent.TransportCreateLobbySuccess : NetworkEvent.TransportJoinLobbySuccess, lobbyCreationResult.Lobby.ToString());
				this.CurrentNetworkPermissions = NetworkPermissions.Unset;
				tlobby = lobbyCreationResult.Lobby;
			}
			return tlobby;
		}

		// Token: 0x060000E3 RID: 227 RVA: 0x00004080 File Offset: 0x00002280
		protected virtual Task<TLobby> ResolveIntendedTarget(CancellationToken token)
		{
			return Task.FromResult<TLobby>(default(TLobby));
		}

		// Token: 0x060000E4 RID: 228 RVA: 0x0000409B File Offset: 0x0000229B
		protected virtual Task<TLobby> CreateNewLobby(CancellationToken token)
		{
			return this.JoinTargetLobby(this.Service.Me, token);
		}

		// Token: 0x060000E5 RID: 229 RVA: 0x000040B0 File Offset: 0x000022B0
		protected virtual void LeaveLobby()
		{
			this.CurrentNetworkPermissions = NetworkPermissions.Unset;
			this.LobbyMembers.Clear();
			this.KickedMembers.Clear();
			this.BannedMembers.Clear();
			if (this.CurrentLobby != null && this.IsValidLobby(this.CurrentLobby))
			{
				EventLog networking = EventLog.Networking;
				NetworkEvent networkEvent = NetworkEvent.TransportLeaveLobby;
				TLobby currentLobby = this.CurrentLobby;
				networking.Report<NetworkEvent>(networkEvent, currentLobby.ToString());
				this.Service.LeaveLobby(this.CurrentLobby);
			}
			base.RefreshLiveness();
			this.CurrentLobby = default(TLobby);
		}

		// Token: 0x060000E6 RID: 230 RVA: 0x00004148 File Offset: 0x00002348
		protected void UpdateLobbyMembers()
		{
			if (this.LobbyStatus != LobbyTransportStatus.Ready || !this.Service.IsValidLobby(this.CurrentLobby))
			{
				this.LobbyMembers.Clear();
				return;
			}
			this.Service.GetOtherLobbyMembers(this.CurrentLobby, ref this.LobbyMembers);
			TTarget lobbyHost = this.Service.GetLobbyHost(this.CurrentLobby);
			bool flag = lobbyHost != null && lobbyHost.IsEquivalent(this.Service.Me);
			if (this.IsHosting != flag)
			{
				EventLog.Networking.Report<NetworkEvent>(NetworkEvent.LobbyDisconnectingHostingButNotHost, string.Format("{0} is not {1}", this.Service.Me, lobbyHost));
				this.RequestDisconnect();
				return;
			}
			this.KickedMembers.RemoveWhere((TTarget t) => !this.LobbyMembers.Contains(t));
		}

		// Token: 0x060000E7 RID: 231 RVA: 0x00004224 File Offset: 0x00002424
		public override string GetDebugInfo()
		{
			NetworkInviteData networkInviteData = default(NetworkInviteData);
			this.SupplyInviteData(ref networkInviteData);
			return string.Format("({0}) T:{1}, {2} ({3} / {4})\n({5}){6}\n({7}) --> {8}", new object[]
			{
				this.ConnectionType,
				this.SendStatus,
				this.LobbyStatus,
				this.IntendedConnectionTarget,
				this.CurrentLobby,
				this.ConnectionType,
				networkInviteData.InviteString,
				this.ConnectionType,
				this.Stats.Summary
			});
		}

		// Token: 0x060000E8 RID: 232
		protected abstract TransportSendResult SendToClient(TTarget client, byte[] data);

		// Token: 0x060000E9 RID: 233 RVA: 0x000042CC File Offset: 0x000024CC
		protected virtual TransportSendResult SendToClients(byte[] data)
		{
			TransportSendResult transportSendResult = TransportSendResult.Success;
			foreach (TTarget ttarget in this.LobbyMembers)
			{
				if (!this.KickedMembers.Contains(ttarget) && !this.BannedMembers.Contains(ttarget))
				{
					TransportSendResult transportSendResult2 = this.SendToClient(ttarget, data);
					if (transportSendResult2 != TransportSendResult.Success)
					{
						transportSendResult = transportSendResult2;
					}
				}
			}
			return transportSendResult;
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x060000EA RID: 234 RVA: 0x00004348 File Offset: 0x00002548
		public override TransportConnectionStatus ConnectionStatus
		{
			get
			{
				if (this.LobbyStatus == LobbyTransportStatus.Unstarted)
				{
					return TransportConnectionStatus.Disconnected;
				}
				if (this.IsHosting)
				{
					return TransportConnectionStatus.ActiveHosting;
				}
				return TransportConnectionStatus.ActiveClient;
			}
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x060000EB RID: 235 RVA: 0x0000435F File Offset: 0x0000255F
		public override TransportSendStatus SendStatus
		{
			get
			{
				if (this.LobbyStatus != LobbyTransportStatus.Ready)
				{
					return TransportSendStatus.NoSendNotConnected;
				}
				if (this.IsHosting)
				{
					if (this.LobbyMembers.Count <= 0)
					{
						return TransportSendStatus.NoSendNoClients;
					}
					return TransportSendStatus.Ready;
				}
				else
				{
					if (!this.IsValidLobby(this.CurrentLobby))
					{
						return TransportSendStatus.NoSendNotConnected;
					}
					return TransportSendStatus.Ready;
				}
			}
		}

		// Token: 0x060000EC RID: 236 RVA: 0x00004398 File Offset: 0x00002598
		protected virtual TransportSendResult SendToHost(byte[] data)
		{
			TTarget lobbyHost = this.Service.GetLobbyHost(this.CurrentLobby);
			if (lobbyHost == null || lobbyHost.IsEquivalent(this.Service.Me))
			{
				EventLog.Networking.Report<NetworkEvent>(NetworkEvent.TransportDisconnectInvalidHost, (lobbyHost != null) ? lobbyHost.ToString() : null);
				this.RequestDisconnect();
				return TransportSendResult.FailedNotConnected;
			}
			return this.SendToClient(lobbyHost, data);
		}

		// Token: 0x060000ED RID: 237 RVA: 0x00004414 File Offset: 0x00002614
		public override TransportSendResult Send(byte[] data)
		{
			if (this.LobbyStatus != LobbyTransportStatus.Ready)
			{
				return TransportSendResult.FailedNotConnected;
			}
			if (data != null)
			{
				this.Stats.ReportPacket(data.Length, true, this.LobbyMembers.Count);
			}
			TransportSendResult transportSendResult;
			try
			{
				if (this.CurrentLobby == null)
				{
					transportSendResult = TransportSendResult.FailedNotConnected;
				}
				else if (this.IsHosting)
				{
					transportSendResult = this.SendToClients(data);
				}
				else
				{
					transportSendResult = this.SendToHost(data);
				}
			}
			catch (Exception ex)
			{
				Debug.LogWarning(ex);
				transportSendResult = TransportSendResult.FailedError;
			}
			return transportSendResult;
		}

		// Token: 0x060000EE RID: 238 RVA: 0x00004494 File Offset: 0x00002694
		protected void ReceiveData(TTarget source, byte[] data)
		{
			if (source.IsEquivalent(this.Service.Me))
			{
				EventLog.Networking.Report<NetworkEvent>(NetworkEvent.TransportReceivedOwnData, source.ToString());
				return;
			}
			if (data == null)
			{
				return;
			}
			if (data.SequenceEqual(LobbyNetworkTransport<TTarget, TLobby>.KickMessage))
			{
				this.RequestDisconnect();
				return;
			}
			if (this.KickedMembers.Contains(source) || this.BannedMembers.Contains(source))
			{
				return;
			}
			base.RefreshLiveness();
			this.Stats.ReportPacket(data.Length, false, 1);
			base.ReportReceive(source, data);
		}

		// Token: 0x060000EF RID: 239 RVA: 0x00004534 File Offset: 0x00002734
		public override bool IsTargetConnected(INetworkTarget target)
		{
			foreach (TTarget ttarget in this.LobbyMembers)
			{
				if (ttarget.IsEquivalent(target))
				{
					return true;
				}
			}
			return !this.IsHosting && target.IsEquivalent(this.IntendedConnectionTarget);
		}

		// Token: 0x0400008B RID: 139
		public static readonly byte[] KickMessage = Encoding.ASCII.GetBytes("kick");

		// Token: 0x0400008D RID: 141
		public TTarget IntendedConnectionTarget;

		// Token: 0x0400008E RID: 142
		protected TTarget SuspendedConnectionTarget;

		// Token: 0x0400008F RID: 143
		public JoinCode LobbyJoinCode;

		// Token: 0x04000090 RID: 144
		public const int MaxRetries = 3;

		// Token: 0x04000091 RID: 145
		protected int RemainingRetries;

		// Token: 0x04000092 RID: 146
		protected List<TTarget> LobbyMembers = new List<TTarget>();

		// Token: 0x04000093 RID: 147
		protected HashSet<TTarget> KickedMembers = new HashSet<TTarget>();

		// Token: 0x04000094 RID: 148
		protected HashSet<TTarget> BannedMembers = new HashSet<TTarget>();

		// Token: 0x04000095 RID: 149
		protected LobbyNetworkTransport<TTarget, TLobby>.LobbyTask CurrentTask;

		// Token: 0x04000096 RID: 150
		private NetworkPermissions CurrentNetworkPermissions;

		// Token: 0x0200002E RID: 46
		protected struct LobbyTask
		{
			// Token: 0x04000097 RID: 151
			public Task<TLobby> Task;

			// Token: 0x04000098 RID: 152
			public TTarget Target;

			// Token: 0x04000099 RID: 153
			public CancellationTokenSource CancellationToken;
		}
	}
}
