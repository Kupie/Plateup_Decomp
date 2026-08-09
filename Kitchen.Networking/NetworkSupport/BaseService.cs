using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Platforms;
using UnityEngine;

namespace Kitchen.NetworkSupport
{
	// Token: 0x0200000C RID: 12
	public abstract class BaseService<TTarget, TLobby> : MonoBehaviour, INetworkService where TTarget : INetworkTarget
	{
		// Token: 0x1700000C RID: 12
		// (get) Token: 0x0600002F RID: 47 RVA: 0x000022EC File Offset: 0x000004EC
		public EventLog Events
		{
			get
			{
				return EventLog.Networking;
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000030 RID: 48 RVA: 0x000022F3 File Offset: 0x000004F3
		// (set) Token: 0x06000031 RID: 49 RVA: 0x000022FB File Offset: 0x000004FB
		public PlatformState State { get; protected set; }

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000032 RID: 50 RVA: 0x00002304 File Offset: 0x00000504
		// (set) Token: 0x06000033 RID: 51 RVA: 0x0000230C File Offset: 0x0000050C
		public bool ShouldConnect { get; set; }

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000034 RID: 52
		public abstract string Name { get; }

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000035 RID: 53 RVA: 0x00002315 File Offset: 0x00000515
		public virtual bool IsCrossplay
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000036 RID: 54 RVA: 0x00002315 File Offset: 0x00000515
		public virtual bool CanAcceptJoinCode
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06000037 RID: 55
		public abstract Task<Result<INetworkTarget>> GetTargetFromJoinCode(JoinCode invite);

		// Token: 0x06000038 RID: 56 RVA: 0x00002318 File Offset: 0x00000518
		public virtual bool CanHandleTarget(INetworkTarget target)
		{
			return target is TTarget;
		}

		// Token: 0x06000039 RID: 57
		public abstract INetworkTransport GetNewTransport(JoinCode join_code);

		// Token: 0x0600003A RID: 58
		public abstract Task<Result<INetworkTarget>> CanHandleInvite(NetworkInviteData data);

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x0600003B RID: 59
		public abstract TTarget Me { get; }

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x0600003C RID: 60 RVA: 0x00002323 File Offset: 0x00000523
		public virtual string NetworkAccessIdentifier
		{
			get
			{
				return this.Name;
			}
		}

		// Token: 0x0600003D RID: 61
		public abstract Task<BaseService<TTarget, TLobby>.LobbyCreationResult> CreateNewLobby(JoinCode join_code, CancellationToken token);

		// Token: 0x0600003E RID: 62
		public abstract void LeaveLobby(TLobby lobby);

		// Token: 0x0600003F RID: 63 RVA: 0x0000232B File Offset: 0x0000052B
		public virtual void HandleHostDisconnect(TLobby lobby)
		{
			this.LeaveLobby(lobby);
		}

		// Token: 0x06000040 RID: 64
		public abstract Task<BaseService<TTarget, TLobby>.LobbyCreationResult> JoinLobby(TTarget target, CancellationToken token);

		// Token: 0x06000041 RID: 65
		public abstract void GetOtherLobbyMembers(TLobby lobby, ref List<TTarget> result);

		// Token: 0x06000042 RID: 66
		public abstract TTarget GetLobbyHost(TLobby lobby);

		// Token: 0x06000043 RID: 67 RVA: 0x00002334 File Offset: 0x00000534
		public virtual Task<string> SetLobbyJoinCode(TLobby lobby, string[] candidates)
		{
			return Task.FromResult<string>("");
		}

		// Token: 0x06000044 RID: 68
		public abstract void SetLobbyPermission(TLobby lobby, NetworkPermissions perms);

		// Token: 0x06000045 RID: 69
		public abstract bool IsValidLobby(TLobby lobby);

		// Token: 0x06000046 RID: 70
		public abstract string GetUsernameInLobby(TLobby lobby, TTarget user);

		// Token: 0x06000047 RID: 71 RVA: 0x00002340 File Offset: 0x00000540
		protected virtual void ConnectToService()
		{
			if (this.State == PlatformState.Ready)
			{
				return;
			}
			Platform.Current.AddAccessRequest(this.NetworkAccessIdentifier);
			this.State = PlatformState.Starting;
			Task.Run(async delegate
			{
				try
				{
					this.State = ((await this.PerformConnectToService()) ? PlatformState.Ready : PlatformState.Failed);
				}
				catch (CancelledByUserException)
				{
					this.Events.Report<NetworkEvent>(NetworkEvent.DisconnectingAfterUserCancellation);
					this.DisconnectFromService();
				}
				catch (NotPossibleException ex)
				{
					this.Events.Report<NetworkEvent>(NetworkEvent.DisconnectingAfterPermanentFailure, ex);
					this.DisconnectFromService();
				}
				catch (Exception ex2)
				{
					Debug.LogError(ex2);
					throw;
				}
			});
		}

		// Token: 0x06000048 RID: 72 RVA: 0x00002376 File Offset: 0x00000576
		public virtual void DisconnectFromService()
		{
			Platform.Current.RemoveAccessRequest(this.NetworkAccessIdentifier);
			this.PerformDisconnectFromService();
			this.State = PlatformState.NotStarted;
			this.ShouldConnect = false;
		}

		// Token: 0x06000049 RID: 73 RVA: 0x0000239C File Offset: 0x0000059C
		protected virtual void Awake()
		{
			this.State = PlatformState.NotStarted;
			NetworkServices.Available.RemoveAll((INetworkService p) => p.GetType() == base.GetType());
			this.SetSingleton();
		}

		// Token: 0x0600004A RID: 74 RVA: 0x000023C4 File Offset: 0x000005C4
		protected virtual void Update()
		{
			if (this.ConnectionMaintainer == null)
			{
				this.ConnectionMaintainer = new NetworkConnectionMaintainer(this);
			}
			this.PerformUpdate();
			bool flag = this.State == PlatformState.NotStarted && this.ShouldConnect;
			bool flag2 = this.State == PlatformState.Failed && this.ConnectionMaintainer.ShouldReconnect();
			if (flag || flag2)
			{
				this.ConnectToService();
				return;
			}
			bool flag3 = (this.State == PlatformState.Starting || this.State == PlatformState.Ready) && !this.ShouldConnect;
			bool flag4 = this.State == PlatformState.Ready && this.ConnectionMaintainer.ShouldTimeout();
			if (flag3 || flag4)
			{
				this.DisconnectFromService();
				return;
			}
			if (this.State == PlatformState.Ready && this.ShouldConnect)
			{
				this.PerformConnectedUpdate();
				return;
			}
		}

		// Token: 0x0600004B RID: 75 RVA: 0x0000247B File Offset: 0x0000067B
		private void OnDestroy()
		{
			this.DisconnectFromService();
		}

		// Token: 0x0600004C RID: 76
		public abstract TransportSendResult SendData(TLobby lobby, TTarget user, byte[] data);

		// Token: 0x14000002 RID: 2
		// (add) Token: 0x0600004D RID: 77 RVA: 0x00002484 File Offset: 0x00000684
		// (remove) Token: 0x0600004E RID: 78 RVA: 0x000024BC File Offset: 0x000006BC
		public event Action<TTarget, byte[]> OnNetworkMessage = delegate
		{
		};

		// Token: 0x14000003 RID: 3
		// (add) Token: 0x0600004F RID: 79 RVA: 0x000024F4 File Offset: 0x000006F4
		// (remove) Token: 0x06000050 RID: 80 RVA: 0x0000252C File Offset: 0x0000072C
		public event Action<TTarget, TLobby> OnLobbyMemberChange = delegate
		{
		};

		// Token: 0x06000051 RID: 81 RVA: 0x00002561 File Offset: 0x00000761
		protected void HandleNetworkMessage(TTarget t, byte[] b)
		{
			this.OnNetworkMessage(t, b);
		}

		// Token: 0x06000052 RID: 82 RVA: 0x00002570 File Offset: 0x00000770
		protected void HandleLobbyMemberChange(TTarget t, TLobby l)
		{
			this.OnLobbyMemberChange(t, l);
		}

		// Token: 0x06000053 RID: 83
		protected abstract void SetSingleton();

		// Token: 0x06000054 RID: 84 RVA: 0x0000257F File Offset: 0x0000077F
		protected virtual void PerformConnectedUpdate()
		{
		}

		// Token: 0x06000055 RID: 85 RVA: 0x0000257F File Offset: 0x0000077F
		protected virtual void PerformUpdate()
		{
		}

		// Token: 0x06000056 RID: 86
		protected abstract Task<bool> PerformConnectToService();

		// Token: 0x06000057 RID: 87
		protected abstract void PerformDisconnectFromService();

		// Token: 0x06000058 RID: 88
		public abstract bool IsInLobby(TLobby lobby);

		// Token: 0x06000059 RID: 89 RVA: 0x0000257F File Offset: 0x0000077F
		public virtual void KickFromLobby(TLobby current_lobby, TTarget t_target)
		{
		}

		// Token: 0x04000007 RID: 7
		protected NetworkConnectionMaintainer ConnectionMaintainer;

		// Token: 0x0200000D RID: 13
		public struct LobbyCreationResult
		{
			// Token: 0x17000014 RID: 20
			// (get) Token: 0x0600005D RID: 93 RVA: 0x0000263C File Offset: 0x0000083C
			public static BaseService<TTarget, TLobby>.LobbyCreationResult Fail
			{
				get
				{
					return default(BaseService<TTarget, TLobby>.LobbyCreationResult);
				}
			}

			// Token: 0x17000015 RID: 21
			// (get) Token: 0x0600005E RID: 94 RVA: 0x00002654 File Offset: 0x00000854
			public static BaseService<TTarget, TLobby>.LobbyCreationResult Abandon
			{
				get
				{
					return new BaseService<TTarget, TLobby>.LobbyCreationResult
					{
						AbandonFurtherAttempts = true
					};
				}
			}

			// Token: 0x0400000A RID: 10
			public TLobby Lobby;

			// Token: 0x0400000B RID: 11
			public bool Success;

			// Token: 0x0400000C RID: 12
			public bool AbandonFurtherAttempts;
		}
	}
}
