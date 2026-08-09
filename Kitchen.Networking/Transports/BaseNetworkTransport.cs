using System;
using System.Collections.Generic;
using Kitchen.NetworkSupport;
using Platforms;

namespace Kitchen.Transports
{
	// Token: 0x0200002A RID: 42
	public abstract class BaseNetworkTransport<TTarget, TLobby> : INetworkTransport, ILiveness where TTarget : INetworkTarget
	{
		// Token: 0x17000026 RID: 38
		// (get) Token: 0x060000A7 RID: 167
		protected abstract BaseService<TTarget, TLobby> Service { get; }

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x060000A8 RID: 168
		public abstract ConnectionType ConnectionType { get; }

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x060000A9 RID: 169
		public abstract bool IsHosting { get; }

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x060000AA RID: 170
		public abstract TransportConnectionStatus ConnectionStatus { get; }

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x060000AB RID: 171
		public abstract TransportSendStatus SendStatus { get; }

		// Token: 0x060000AC RID: 172 RVA: 0x00002318 File Offset: 0x00000518
		public bool IsValidTarget(INetworkTarget target)
		{
			return target is TTarget;
		}

		// Token: 0x060000AD RID: 173 RVA: 0x0000257F File Offset: 0x0000077F
		public virtual void Initialise()
		{
		}

		// Token: 0x060000AE RID: 174 RVA: 0x0000372E File Offset: 0x0000192E
		public virtual void Dispose()
		{
			EventLog.Networking.Report<NetworkEvent>(NetworkEvent.TransportDisconnectDisposing);
			this.RequestDisconnect();
		}

		// Token: 0x14000004 RID: 4
		// (add) Token: 0x060000AF RID: 175 RVA: 0x00003744 File Offset: 0x00001944
		// (remove) Token: 0x060000B0 RID: 176 RVA: 0x0000377C File Offset: 0x0000197C
		public event Action<INetworkTarget, byte[]> OnReceive = delegate(INetworkTarget target, byte[] bytes)
		{
		};

		// Token: 0x060000B1 RID: 177 RVA: 0x000037B1 File Offset: 0x000019B1
		protected void ReportReceive(INetworkTarget target, byte[] data)
		{
			this.OnReceive(target, data);
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x060000B2 RID: 178 RVA: 0x000037C0 File Offset: 0x000019C0
		public bool IsLive
		{
			get
			{
				return this.Liveness.IsLive;
			}
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x060000B3 RID: 179 RVA: 0x000037CD File Offset: 0x000019CD
		public bool IsGoodQuality
		{
			get
			{
				return this.Liveness.IsGoodQuality;
			}
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x000037DA File Offset: 0x000019DA
		public void RefreshLiveness()
		{
			this.IsDueLivenessRefresh = true;
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x000037E3 File Offset: 0x000019E3
		protected void ApplyLivenessRefresh()
		{
			if (this.IsDueLivenessRefresh)
			{
				this.IsDueLivenessRefresh = false;
				this.Liveness.RefreshLiveness();
			}
		}

		// Token: 0x060000B6 RID: 182 RVA: 0x000037FF File Offset: 0x000019FF
		public virtual void Update()
		{
			this.Stats.Update();
			this.ApplyLivenessRefresh();
		}

		// Token: 0x060000B7 RID: 183
		public abstract TransportSendResult Send(byte[] data);

		// Token: 0x060000B8 RID: 184
		public abstract bool RequestJoinServer(INetworkTarget target);

		// Token: 0x060000B9 RID: 185
		public abstract void RequestStartServer();

		// Token: 0x060000BA RID: 186
		public abstract void RequestDisconnect();

		// Token: 0x060000BB RID: 187
		public abstract string GetTargetName(INetworkTarget target);

		// Token: 0x060000BC RID: 188
		public abstract void SupplyInviteData(ref NetworkInviteData invite_data);

		// Token: 0x060000BD RID: 189
		public abstract bool IsTargetConnected(INetworkTarget target);

		// Token: 0x060000BE RID: 190
		public abstract string GetDebugInfo();

		// Token: 0x060000BF RID: 191
		public abstract void GetConnectedPlayers(ref List<NetworkTargetDescription> users);

		// Token: 0x060000C0 RID: 192
		public abstract void RequestKickUser(INetworkTarget target);

		// Token: 0x060000C1 RID: 193
		public abstract void RequestBanUser(INetworkTarget target);

		// Token: 0x060000C2 RID: 194
		public abstract void RequestSuspend();

		// Token: 0x060000C3 RID: 195
		public abstract void RequestUnsuspend();

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x060000C4 RID: 196 RVA: 0x00002071 File Offset: 0x00000271
		public virtual bool ShouldBeActive
		{
			get
			{
				return true;
			}
		}

		// Token: 0x04000080 RID: 128
		public NetworkTransportStats Stats = new NetworkTransportStats();

		// Token: 0x04000081 RID: 129
		public NetworkLiveness Liveness = new NetworkLiveness();

		// Token: 0x04000083 RID: 131
		protected bool IsDueLivenessRefresh;
	}
}
