using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using FlyingWormConsole3.LiteNetLib.Utils;

namespace FlyingWormConsole3.LiteNetLib
{
	// Token: 0x0200002F RID: 47
	public sealed class NatPunchModule
	{
		// Token: 0x06000121 RID: 289 RVA: 0x00006698 File Offset: 0x00004898
		internal NatPunchModule(NetSocket socket)
		{
			this._socket = socket;
			this._netPacketProcessor.SubscribeReusable<NatPunchModule.NatIntroduceResponsePacket>(new Action<NatPunchModule.NatIntroduceResponsePacket>(this.OnNatIntroductionResponse));
			this._netPacketProcessor.SubscribeReusable<NatPunchModule.NatIntroduceRequestPacket, IPEndPoint>(new Action<NatPunchModule.NatIntroduceRequestPacket, IPEndPoint>(this.OnNatIntroductionRequest));
			this._netPacketProcessor.SubscribeReusable<NatPunchModule.NatPunchPacket, IPEndPoint>(new Action<NatPunchModule.NatPunchPacket, IPEndPoint>(this.OnNatPunch));
		}

		// Token: 0x06000122 RID: 290 RVA: 0x00006734 File Offset: 0x00004934
		internal void ProcessMessage(IPEndPoint senderEndPoint, NetPacket packet)
		{
			NetDataReader cacheReader = this._cacheReader;
			lock (cacheReader)
			{
				this._cacheReader.SetSource(packet.RawData, 1, packet.Size);
				this._netPacketProcessor.ReadAllPackets(this._cacheReader, senderEndPoint);
			}
		}

		// Token: 0x06000123 RID: 291 RVA: 0x00006798 File Offset: 0x00004998
		public void Init(INatPunchListener listener)
		{
			this._natPunchListener = listener;
		}

		// Token: 0x06000124 RID: 292 RVA: 0x000067A4 File Offset: 0x000049A4
		private void Send<T>(T packet, IPEndPoint target) where T : class, new()
		{
			SocketError socketError = SocketError.Success;
			this._cacheWriter.Reset();
			this._cacheWriter.Put(16);
			this._netPacketProcessor.Write<T>(this._cacheWriter, packet);
			this._socket.SendTo(this._cacheWriter.Data, 0, this._cacheWriter.Length, target, ref socketError);
		}

		// Token: 0x06000125 RID: 293 RVA: 0x00006804 File Offset: 0x00004A04
		public void NatIntroduce(IPEndPoint hostInternal, IPEndPoint hostExternal, IPEndPoint clientInternal, IPEndPoint clientExternal, string additionalInfo)
		{
			NatPunchModule.NatIntroduceResponsePacket natIntroduceResponsePacket = new NatPunchModule.NatIntroduceResponsePacket
			{
				Token = additionalInfo
			};
			natIntroduceResponsePacket.Internal = hostInternal;
			natIntroduceResponsePacket.External = hostExternal;
			this.Send<NatPunchModule.NatIntroduceResponsePacket>(natIntroduceResponsePacket, clientExternal);
			natIntroduceResponsePacket.Internal = clientInternal;
			natIntroduceResponsePacket.External = clientExternal;
			this.Send<NatPunchModule.NatIntroduceResponsePacket>(natIntroduceResponsePacket, hostExternal);
		}

		// Token: 0x06000126 RID: 294 RVA: 0x00006850 File Offset: 0x00004A50
		public void PollEvents()
		{
			if (this._natPunchListener == null || (this._successEvents.Count == 0 && this._requestEvents.Count == 0))
			{
				return;
			}
			Queue<NatPunchModule.SuccessEventData> successEvents = this._successEvents;
			lock (successEvents)
			{
				while (this._successEvents.Count > 0)
				{
					NatPunchModule.SuccessEventData successEventData = this._successEvents.Dequeue();
					this._natPunchListener.OnNatIntroductionSuccess(successEventData.TargetEndPoint, successEventData.Type, successEventData.Token);
				}
			}
			Queue<NatPunchModule.RequestEventData> requestEvents = this._requestEvents;
			lock (requestEvents)
			{
				while (this._requestEvents.Count > 0)
				{
					NatPunchModule.RequestEventData requestEventData = this._requestEvents.Dequeue();
					this._natPunchListener.OnNatIntroductionRequest(requestEventData.LocalEndPoint, requestEventData.RemoteEndPoint, requestEventData.Token);
				}
			}
		}

		// Token: 0x06000127 RID: 295 RVA: 0x0000694C File Offset: 0x00004B4C
		public void SendNatIntroduceRequest(string host, int port, string additionalInfo)
		{
			this.SendNatIntroduceRequest(NetUtils.MakeEndPoint(host, port), additionalInfo);
		}

		// Token: 0x06000128 RID: 296 RVA: 0x0000695C File Offset: 0x00004B5C
		public void SendNatIntroduceRequest(IPEndPoint masterServerEndPoint, string additionalInfo)
		{
			string text = NetUtils.GetLocalIp(LocalAddrType.IPv4);
			if (string.IsNullOrEmpty(text))
			{
				text = NetUtils.GetLocalIp(LocalAddrType.IPv6);
			}
			this.Send<NatPunchModule.NatIntroduceRequestPacket>(new NatPunchModule.NatIntroduceRequestPacket
			{
				Internal = NetUtils.MakeEndPoint(text, this._socket.LocalPort),
				Token = additionalInfo
			}, masterServerEndPoint);
		}

		// Token: 0x06000129 RID: 297 RVA: 0x000069AC File Offset: 0x00004BAC
		private void OnNatIntroductionRequest(NatPunchModule.NatIntroduceRequestPacket req, IPEndPoint senderEndPoint)
		{
			Queue<NatPunchModule.RequestEventData> requestEvents = this._requestEvents;
			lock (requestEvents)
			{
				this._requestEvents.Enqueue(new NatPunchModule.RequestEventData
				{
					LocalEndPoint = req.Internal,
					RemoteEndPoint = senderEndPoint,
					Token = req.Token
				});
			}
		}

		// Token: 0x0600012A RID: 298 RVA: 0x00006A1C File Offset: 0x00004C1C
		private void OnNatIntroductionResponse(NatPunchModule.NatIntroduceResponsePacket req)
		{
			NatPunchModule.NatPunchPacket natPunchPacket = new NatPunchModule.NatPunchPacket
			{
				Token = req.Token
			};
			this.Send<NatPunchModule.NatPunchPacket>(natPunchPacket, req.Internal);
			SocketError socketError = SocketError.Success;
			this._socket.Ttl = 2;
			this._socket.SendTo(new byte[] { 17 }, 0, 1, req.External, ref socketError);
			this._socket.Ttl = 255;
			natPunchPacket.IsExternal = true;
			this.Send<NatPunchModule.NatPunchPacket>(natPunchPacket, req.External);
		}

		// Token: 0x0600012B RID: 299 RVA: 0x00006A9C File Offset: 0x00004C9C
		private void OnNatPunch(NatPunchModule.NatPunchPacket req, IPEndPoint senderEndPoint)
		{
			Queue<NatPunchModule.SuccessEventData> successEvents = this._successEvents;
			lock (successEvents)
			{
				this._successEvents.Enqueue(new NatPunchModule.SuccessEventData
				{
					TargetEndPoint = senderEndPoint,
					Type = (req.IsExternal ? NatAddressType.External : NatAddressType.Internal),
					Token = req.Token
				});
			}
		}

		// Token: 0x04000146 RID: 326
		private readonly NetSocket _socket;

		// Token: 0x04000147 RID: 327
		private readonly Queue<NatPunchModule.RequestEventData> _requestEvents = new Queue<NatPunchModule.RequestEventData>();

		// Token: 0x04000148 RID: 328
		private readonly Queue<NatPunchModule.SuccessEventData> _successEvents = new Queue<NatPunchModule.SuccessEventData>();

		// Token: 0x04000149 RID: 329
		private readonly NetDataReader _cacheReader = new NetDataReader();

		// Token: 0x0400014A RID: 330
		private readonly NetDataWriter _cacheWriter = new NetDataWriter();

		// Token: 0x0400014B RID: 331
		private readonly NetPacketProcessor _netPacketProcessor = new NetPacketProcessor(256);

		// Token: 0x0400014C RID: 332
		private INatPunchListener _natPunchListener;

		// Token: 0x0400014D RID: 333
		public const int MaxTokenLength = 256;

		// Token: 0x02000074 RID: 116
		private struct RequestEventData
		{
			// Token: 0x040002AB RID: 683
			public IPEndPoint LocalEndPoint;

			// Token: 0x040002AC RID: 684
			public IPEndPoint RemoteEndPoint;

			// Token: 0x040002AD RID: 685
			public string Token;
		}

		// Token: 0x02000075 RID: 117
		private struct SuccessEventData
		{
			// Token: 0x040002AE RID: 686
			public IPEndPoint TargetEndPoint;

			// Token: 0x040002AF RID: 687
			public NatAddressType Type;

			// Token: 0x040002B0 RID: 688
			public string Token;
		}

		// Token: 0x02000076 RID: 118
		private class NatIntroduceRequestPacket
		{
			// Token: 0x1700006E RID: 110
			// (get) Token: 0x06000380 RID: 896 RVA: 0x0000F321 File Offset: 0x0000D521
			// (set) Token: 0x06000381 RID: 897 RVA: 0x0000F329 File Offset: 0x0000D529
			public IPEndPoint Internal { get; set; }

			// Token: 0x1700006F RID: 111
			// (get) Token: 0x06000382 RID: 898 RVA: 0x0000F332 File Offset: 0x0000D532
			// (set) Token: 0x06000383 RID: 899 RVA: 0x0000F33A File Offset: 0x0000D53A
			public string Token { get; set; }
		}

		// Token: 0x02000077 RID: 119
		private class NatIntroduceResponsePacket
		{
			// Token: 0x17000070 RID: 112
			// (get) Token: 0x06000385 RID: 901 RVA: 0x0000F34B File Offset: 0x0000D54B
			// (set) Token: 0x06000386 RID: 902 RVA: 0x0000F353 File Offset: 0x0000D553
			public IPEndPoint Internal { get; set; }

			// Token: 0x17000071 RID: 113
			// (get) Token: 0x06000387 RID: 903 RVA: 0x0000F35C File Offset: 0x0000D55C
			// (set) Token: 0x06000388 RID: 904 RVA: 0x0000F364 File Offset: 0x0000D564
			public IPEndPoint External { get; set; }

			// Token: 0x17000072 RID: 114
			// (get) Token: 0x06000389 RID: 905 RVA: 0x0000F36D File Offset: 0x0000D56D
			// (set) Token: 0x0600038A RID: 906 RVA: 0x0000F375 File Offset: 0x0000D575
			public string Token { get; set; }
		}

		// Token: 0x02000078 RID: 120
		private class NatPunchPacket
		{
			// Token: 0x17000073 RID: 115
			// (get) Token: 0x0600038C RID: 908 RVA: 0x0000F386 File Offset: 0x0000D586
			// (set) Token: 0x0600038D RID: 909 RVA: 0x0000F38E File Offset: 0x0000D58E
			public string Token { get; set; }

			// Token: 0x17000074 RID: 116
			// (get) Token: 0x0600038E RID: 910 RVA: 0x0000F397 File Offset: 0x0000D597
			// (set) Token: 0x0600038F RID: 911 RVA: 0x0000F39F File Offset: 0x0000D59F
			public bool IsExternal { get; set; }
		}
	}
}
