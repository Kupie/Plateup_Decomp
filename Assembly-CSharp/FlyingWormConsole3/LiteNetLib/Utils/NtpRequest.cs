using System;
using System.Net;
using System.Net.Sockets;

namespace FlyingWormConsole3.LiteNetLib.Utils
{
	// Token: 0x02000057 RID: 87
	internal sealed class NtpRequest
	{
		// Token: 0x060002F0 RID: 752 RVA: 0x0000E029 File Offset: 0x0000C229
		public NtpRequest(IPEndPoint endPoint)
		{
			this._ntpEndPoint = endPoint;
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x060002F1 RID: 753 RVA: 0x0000E043 File Offset: 0x0000C243
		public bool NeedToKill
		{
			get
			{
				return this._killTime >= 10000;
			}
		}

		// Token: 0x060002F2 RID: 754 RVA: 0x0000E058 File Offset: 0x0000C258
		public bool Send(NetSocket socket, int time)
		{
			this._resendTime += time;
			this._killTime += time;
			if (this._resendTime < 1000)
			{
				return false;
			}
			SocketError socketError = SocketError.Success;
			NtpPacket ntpPacket = new NtpPacket();
			int num = socket.SendTo(ntpPacket.Bytes, 0, ntpPacket.Bytes.Length, this._ntpEndPoint, ref socketError);
			return socketError == SocketError.Success && num == ntpPacket.Bytes.Length;
		}

		// Token: 0x0400025C RID: 604
		private const int ResendTimer = 1000;

		// Token: 0x0400025D RID: 605
		private const int KillTimer = 10000;

		// Token: 0x0400025E RID: 606
		public const int DefaultPort = 123;

		// Token: 0x0400025F RID: 607
		private readonly IPEndPoint _ntpEndPoint;

		// Token: 0x04000260 RID: 608
		private int _resendTime = 1000;

		// Token: 0x04000261 RID: 609
		private int _killTime;
	}
}
