using System;
using System.Net;
using System.Threading;
using FlyingWormConsole3.LiteNetLib.Utils;

namespace FlyingWormConsole3.LiteNetLib
{
	// Token: 0x02000024 RID: 36
	public class ConnectionRequest
	{
		// Token: 0x17000023 RID: 35
		// (get) Token: 0x060000DA RID: 218 RVA: 0x00005EA5 File Offset: 0x000040A5
		// (set) Token: 0x060000DB RID: 219 RVA: 0x00005EAD File Offset: 0x000040AD
		internal ConnectionRequestResult Result { get; private set; }

		// Token: 0x060000DC RID: 220 RVA: 0x00005EB6 File Offset: 0x000040B6
		private bool TryActivate()
		{
			return Interlocked.CompareExchange(ref this._used, 1, 0) == 0;
		}

		// Token: 0x060000DD RID: 221 RVA: 0x00005EC8 File Offset: 0x000040C8
		internal void UpdateRequest(NetConnectRequestPacket connRequest)
		{
			if (connRequest.ConnectionTime >= this.ConnectionTime)
			{
				this.ConnectionTime = connRequest.ConnectionTime;
				this.ConnectionNumber = connRequest.ConnectionNumber;
			}
		}

		// Token: 0x060000DE RID: 222 RVA: 0x00005EF0 File Offset: 0x000040F0
		internal ConnectionRequest(long connectionId, byte connectionNumber, NetDataReader netDataReader, IPEndPoint endPoint, NetManager listener)
		{
			this.ConnectionTime = connectionId;
			this.ConnectionNumber = connectionNumber;
			this.RemoteEndPoint = endPoint;
			this.Data = netDataReader;
			this._listener = listener;
		}

		// Token: 0x060000DF RID: 223 RVA: 0x00005F20 File Offset: 0x00004120
		public NetPeer AcceptIfKey(string key)
		{
			if (!this.TryActivate())
			{
				return null;
			}
			try
			{
				if (this.Data.GetString() == key)
				{
					this.Result = ConnectionRequestResult.Accept;
				}
			}
			catch
			{
				NetDebug.WriteError("[AC] Invalid incoming data", Array.Empty<object>());
			}
			if (this.Result == ConnectionRequestResult.Accept)
			{
				return this._listener.OnConnectionSolved(this, null, 0, 0);
			}
			this.Result = ConnectionRequestResult.Reject;
			this._listener.OnConnectionSolved(this, null, 0, 0);
			return null;
		}

		// Token: 0x060000E0 RID: 224 RVA: 0x00005FA8 File Offset: 0x000041A8
		public NetPeer Accept()
		{
			if (!this.TryActivate())
			{
				return null;
			}
			this.Result = ConnectionRequestResult.Accept;
			return this._listener.OnConnectionSolved(this, null, 0, 0);
		}

		// Token: 0x060000E1 RID: 225 RVA: 0x00005FCA File Offset: 0x000041CA
		public void Reject(byte[] rejectData, int start, int length, bool force)
		{
			if (!this.TryActivate())
			{
				return;
			}
			this.Result = (force ? ConnectionRequestResult.RejectForce : ConnectionRequestResult.Reject);
			this._listener.OnConnectionSolved(this, rejectData, start, length);
		}

		// Token: 0x060000E2 RID: 226 RVA: 0x00005FF3 File Offset: 0x000041F3
		public void Reject(byte[] rejectData, int start, int length)
		{
			this.Reject(rejectData, start, length, false);
		}

		// Token: 0x060000E3 RID: 227 RVA: 0x00005FFF File Offset: 0x000041FF
		public void RejectForce(byte[] rejectData, int start, int length)
		{
			this.Reject(rejectData, start, length, true);
		}

		// Token: 0x060000E4 RID: 228 RVA: 0x0000600B File Offset: 0x0000420B
		public void RejectForce()
		{
			this.Reject(null, 0, 0, true);
		}

		// Token: 0x060000E5 RID: 229 RVA: 0x00006017 File Offset: 0x00004217
		public void RejectForce(byte[] rejectData)
		{
			this.Reject(rejectData, 0, rejectData.Length, true);
		}

		// Token: 0x060000E6 RID: 230 RVA: 0x00006025 File Offset: 0x00004225
		public void RejectForce(NetDataWriter rejectData)
		{
			this.Reject(rejectData.Data, 0, rejectData.Length, true);
		}

		// Token: 0x060000E7 RID: 231 RVA: 0x0000603B File Offset: 0x0000423B
		public void Reject()
		{
			this.Reject(null, 0, 0, false);
		}

		// Token: 0x060000E8 RID: 232 RVA: 0x00006047 File Offset: 0x00004247
		public void Reject(byte[] rejectData)
		{
			this.Reject(rejectData, 0, rejectData.Length, false);
		}

		// Token: 0x060000E9 RID: 233 RVA: 0x00006055 File Offset: 0x00004255
		public void Reject(NetDataWriter rejectData)
		{
			this.Reject(rejectData.Data, 0, rejectData.Length, false);
		}

		// Token: 0x0400011F RID: 287
		private readonly NetManager _listener;

		// Token: 0x04000120 RID: 288
		private int _used;

		// Token: 0x04000121 RID: 289
		public readonly NetDataReader Data;

		// Token: 0x04000123 RID: 291
		internal long ConnectionTime;

		// Token: 0x04000124 RID: 292
		internal byte ConnectionNumber;

		// Token: 0x04000125 RID: 293
		public readonly IPEndPoint RemoteEndPoint;
	}
}
