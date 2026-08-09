using System;
using System.Net;
using System.Net.Sockets;
using System.Threading;

namespace FlyingWormConsole3.LiteNetLib
{
	// Token: 0x02000045 RID: 69
	internal sealed class NetSocket
	{
		// Token: 0x1700003C RID: 60
		// (get) Token: 0x060001E1 RID: 481 RVA: 0x0000A3EA File Offset: 0x000085EA
		// (set) Token: 0x060001E2 RID: 482 RVA: 0x0000A3F2 File Offset: 0x000085F2
		public int LocalPort { get; private set; }

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x060001E3 RID: 483 RVA: 0x0000A3FB File Offset: 0x000085FB
		// (set) Token: 0x060001E4 RID: 484 RVA: 0x0000A42C File Offset: 0x0000862C
		public short Ttl
		{
			get
			{
				if (this._udpSocketv4.AddressFamily == AddressFamily.InterNetworkV6)
				{
					return (short)this._udpSocketv4.GetSocketOption(SocketOptionLevel.IPv6, SocketOptionName.HopLimit);
				}
				return this._udpSocketv4.Ttl;
			}
			set
			{
				if (this._udpSocketv4.AddressFamily == AddressFamily.InterNetworkV6)
				{
					this._udpSocketv4.SetSocketOption(SocketOptionLevel.IPv6, SocketOptionName.HopLimit, (int)value);
					return;
				}
				this._udpSocketv4.Ttl = value;
			}
		}

		// Token: 0x060001E6 RID: 486 RVA: 0x0000A475 File Offset: 0x00008675
		public NetSocket(NetManager listener)
		{
			this._listener = listener;
		}

		// Token: 0x060001E7 RID: 487 RVA: 0x0000A484 File Offset: 0x00008684
		private bool IsActive()
		{
			return this.IsRunning;
		}

		// Token: 0x060001E8 RID: 488 RVA: 0x0000A490 File Offset: 0x00008690
		private bool ProcessError(SocketException ex, EndPoint bufferEndPoint)
		{
			SocketError socketErrorCode = ex.SocketErrorCode;
			if (socketErrorCode <= SocketError.NotSocket)
			{
				if (socketErrorCode == SocketError.Interrupted || socketErrorCode == SocketError.NotSocket)
				{
					return true;
				}
			}
			else if (socketErrorCode == SocketError.MessageSize || socketErrorCode == SocketError.ConnectionReset || socketErrorCode == SocketError.TimedOut)
			{
				return false;
			}
			NetDebug.WriteError("[R]Error code: {0} - {1}", new object[]
			{
				(int)ex.SocketErrorCode,
				ex.ToString()
			});
			this._listener.OnMessageReceived(null, ex.SocketErrorCode, (IPEndPoint)bufferEndPoint);
			return false;
		}

		// Token: 0x060001E9 RID: 489 RVA: 0x0000A51A File Offset: 0x0000871A
		public void ManualReceive()
		{
			this.ManualReceive(this._udpSocketv4, this._bufferEndPointv4);
			if (this._udpSocketv6 != null && this._udpSocketv6 != this._udpSocketv4)
			{
				this.ManualReceive(this._udpSocketv6, this._bufferEndPointv6);
			}
		}

		// Token: 0x060001EA RID: 490 RVA: 0x0000A558 File Offset: 0x00008758
		private bool ManualReceive(Socket socket, EndPoint bufferEndPoint)
		{
			try
			{
				int i = socket.Available;
				if (i == 0)
				{
					return false;
				}
				while (i > 0)
				{
					NetPacket packet = this._listener.NetPacketPool.GetPacket(NetConstants.MaxPacketSize);
					packet.Size = socket.ReceiveFrom(packet.RawData, 0, NetConstants.MaxPacketSize, SocketFlags.None, ref bufferEndPoint);
					this._listener.OnMessageReceived(packet, SocketError.Success, (IPEndPoint)bufferEndPoint);
					i -= packet.Size;
				}
			}
			catch (SocketException ex)
			{
				return this.ProcessError(ex, bufferEndPoint);
			}
			catch (ObjectDisposedException)
			{
				return true;
			}
			return false;
		}

		// Token: 0x060001EB RID: 491 RVA: 0x0000A5F8 File Offset: 0x000087F8
		private void ReceiveLogic(object state)
		{
			Socket socket = (Socket)state;
			EndPoint endPoint = new IPEndPoint((socket.AddressFamily == AddressFamily.InterNetwork) ? IPAddress.Any : IPAddress.IPv6Any, 0);
			while (this.IsActive())
			{
				NetPacket packet;
				try
				{
					if (socket.Available == 0 && !socket.Poll(500000, SelectMode.SelectRead))
					{
						continue;
					}
					packet = this._listener.NetPacketPool.GetPacket(NetConstants.MaxPacketSize);
					packet.Size = socket.ReceiveFrom(packet.RawData, 0, NetConstants.MaxPacketSize, SocketFlags.None, ref endPoint);
				}
				catch (SocketException ex)
				{
					if (this.ProcessError(ex, endPoint))
					{
						break;
					}
					continue;
				}
				catch (ObjectDisposedException)
				{
					break;
				}
				this._listener.OnMessageReceived(packet, SocketError.Success, (IPEndPoint)endPoint);
			}
		}

		// Token: 0x060001EC RID: 492 RVA: 0x0000A6C0 File Offset: 0x000088C0
		public bool Bind(IPAddress addressIPv4, IPAddress addressIPv6, int port, bool reuseAddress, IPv6Mode ipv6Mode, bool manualMode)
		{
			if (this.IsActive())
			{
				return false;
			}
			bool flag = ipv6Mode == IPv6Mode.DualMode && NetSocket.IPv6Support;
			this._udpSocketv4 = new Socket(flag ? AddressFamily.InterNetworkV6 : AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
			if (!this.BindSocket(this._udpSocketv4, new IPEndPoint(flag ? addressIPv6 : addressIPv4, port), reuseAddress, ipv6Mode))
			{
				return false;
			}
			this.LocalPort = ((IPEndPoint)this._udpSocketv4.LocalEndPoint).Port;
			if (flag)
			{
				this._udpSocketv6 = this._udpSocketv4;
			}
			this.IsRunning = true;
			if (!manualMode)
			{
				this._threadv4 = new Thread(new ParameterizedThreadStart(this.ReceiveLogic))
				{
					Name = "SocketThreadv4(" + this.LocalPort.ToString() + ")",
					IsBackground = true
				};
				this._threadv4.Start(this._udpSocketv4);
			}
			else
			{
				this._bufferEndPointv4 = new IPEndPoint(IPAddress.Any, 0);
			}
			if (!NetSocket.IPv6Support || ipv6Mode != IPv6Mode.SeparateSocket)
			{
				return true;
			}
			this._udpSocketv6 = new Socket(AddressFamily.InterNetworkV6, SocketType.Dgram, ProtocolType.Udp);
			if (this.BindSocket(this._udpSocketv6, new IPEndPoint(addressIPv6, this.LocalPort), reuseAddress, ipv6Mode))
			{
				if (manualMode)
				{
					this._bufferEndPointv6 = new IPEndPoint(IPAddress.IPv6Any, 0);
				}
				else
				{
					this._threadv6 = new Thread(new ParameterizedThreadStart(this.ReceiveLogic))
					{
						Name = "SocketThreadv6(" + this.LocalPort.ToString() + ")",
						IsBackground = true
					};
					this._threadv6.Start(this._udpSocketv6);
				}
			}
			return true;
		}

		// Token: 0x060001ED RID: 493 RVA: 0x0000A860 File Offset: 0x00008A60
		private bool BindSocket(Socket socket, IPEndPoint ep, bool reuseAddress, IPv6Mode ipv6Mode)
		{
			socket.ReceiveTimeout = 500;
			socket.SendTimeout = 500;
			socket.ReceiveBufferSize = 1048576;
			socket.SendBufferSize = 1048576;
			try
			{
				socket.IOControl(-1744830452, new byte[1], null);
			}
			catch
			{
			}
			try
			{
				socket.ExclusiveAddressUse = !reuseAddress;
				socket.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, reuseAddress);
			}
			catch
			{
			}
			if (socket.AddressFamily == AddressFamily.InterNetwork)
			{
				this.Ttl = 255;
				try
				{
					socket.DontFragment = true;
				}
				catch (SocketException ex)
				{
					NetDebug.WriteError("[B]DontFragment error: {0}", new object[] { ex.SocketErrorCode });
				}
				try
				{
					socket.EnableBroadcast = true;
					goto IL_00F8;
				}
				catch (SocketException ex2)
				{
					NetDebug.WriteError("[B]Broadcast error: {0}", new object[] { ex2.SocketErrorCode });
					goto IL_00F8;
				}
			}
			if (ipv6Mode == IPv6Mode.DualMode)
			{
				try
				{
					socket.SetSocketOption(SocketOptionLevel.IPv6, SocketOptionName.IPv6Only, false);
				}
				catch (Exception ex3)
				{
					NetDebug.WriteError("[B]Bind exception (dualmode setting): {0}", new object[] { ex3.ToString() });
				}
			}
			IL_00F8:
			try
			{
				socket.Bind(ep);
				AddressFamily addressFamily = socket.AddressFamily;
			}
			catch (SocketException ex4)
			{
				SocketError socketErrorCode = ex4.SocketErrorCode;
				if (socketErrorCode == SocketError.AddressFamilyNotSupported)
				{
					return true;
				}
				if (socketErrorCode == SocketError.AddressAlreadyInUse && socket.AddressFamily == AddressFamily.InterNetworkV6 && ipv6Mode != IPv6Mode.DualMode)
				{
					try
					{
						socket.SetSocketOption(SocketOptionLevel.IPv6, SocketOptionName.IPv6Only, true);
						socket.Bind(ep);
					}
					catch (SocketException ex5)
					{
						NetDebug.WriteError("[B]Bind exception: {0}, errorCode: {1}", new object[]
						{
							ex5.ToString(),
							ex5.SocketErrorCode
						});
						return false;
					}
					return true;
				}
				NetDebug.WriteError("[B]Bind exception: {0}, errorCode: {1}", new object[]
				{
					ex4.ToString(),
					ex4.SocketErrorCode
				});
				return false;
			}
			return true;
		}

		// Token: 0x060001EE RID: 494 RVA: 0x0000AA7C File Offset: 0x00008C7C
		public bool SendBroadcast(byte[] data, int offset, int size, int port)
		{
			if (!this.IsActive())
			{
				return false;
			}
			bool flag = false;
			bool flag2 = false;
			try
			{
				flag = this._udpSocketv4.SendTo(data, offset, size, SocketFlags.None, new IPEndPoint(IPAddress.Broadcast, port)) > 0;
				if (this._udpSocketv6 != null)
				{
					flag2 = this._udpSocketv6.SendTo(data, offset, size, SocketFlags.None, new IPEndPoint(NetSocket.MulticastAddressV6, port)) > 0;
				}
			}
			catch (Exception ex)
			{
				string text = "[S][MCAST]";
				Exception ex2 = ex;
				NetDebug.WriteError(text + ((ex2 != null) ? ex2.ToString() : null), Array.Empty<object>());
				return flag;
			}
			return flag || flag2;
		}

		// Token: 0x060001EF RID: 495 RVA: 0x0000AB1C File Offset: 0x00008D1C
		public int SendTo(byte[] data, int offset, int size, IPEndPoint remoteEndPoint, ref SocketError errorCode)
		{
			if (!this.IsActive())
			{
				return 0;
			}
			int num;
			try
			{
				Socket socket = this._udpSocketv4;
				if (remoteEndPoint.AddressFamily == AddressFamily.InterNetworkV6 && NetSocket.IPv6Support)
				{
					socket = this._udpSocketv6;
				}
				num = socket.SendTo(data, offset, size, SocketFlags.None, remoteEndPoint);
			}
			catch (SocketException ex)
			{
				SocketError socketErrorCode = ex.SocketErrorCode;
				if (socketErrorCode != SocketError.Interrupted)
				{
					if (socketErrorCode != SocketError.MessageSize)
					{
						if (socketErrorCode == SocketError.NoBufferSpaceAvailable)
						{
							goto IL_005A;
						}
						string text = "[S]";
						SocketException ex2 = ex;
						NetDebug.WriteError(text + ((ex2 != null) ? ex2.ToString() : null), Array.Empty<object>());
					}
					errorCode = ex.SocketErrorCode;
					return -1;
				}
				IL_005A:
				num = 0;
			}
			catch (Exception ex3)
			{
				string text2 = "[S]";
				Exception ex4 = ex3;
				NetDebug.WriteError(text2 + ((ex4 != null) ? ex4.ToString() : null), Array.Empty<object>());
				num = -1;
			}
			return num;
		}

		// Token: 0x060001F0 RID: 496 RVA: 0x0000ABFC File Offset: 0x00008DFC
		public void Close(bool suspend)
		{
			if (!suspend)
			{
				this.IsRunning = false;
			}
			if (this._udpSocketv4 == this._udpSocketv6)
			{
				this._udpSocketv6 = null;
			}
			if (this._udpSocketv4 != null)
			{
				this._udpSocketv4.Close();
			}
			if (this._udpSocketv6 != null)
			{
				this._udpSocketv6.Close();
			}
			this._udpSocketv4 = null;
			this._udpSocketv6 = null;
			if (this._threadv4 != null && this._threadv4 != Thread.CurrentThread)
			{
				this._threadv4.Join();
			}
			if (this._threadv6 != null && this._threadv6 != Thread.CurrentThread)
			{
				this._threadv6.Join();
			}
			this._threadv4 = null;
			this._threadv6 = null;
		}

		// Token: 0x04000213 RID: 531
		public const int ReceivePollingTime = 500000;

		// Token: 0x04000214 RID: 532
		private Socket _udpSocketv4;

		// Token: 0x04000215 RID: 533
		private Socket _udpSocketv6;

		// Token: 0x04000216 RID: 534
		private Thread _threadv4;

		// Token: 0x04000217 RID: 535
		private Thread _threadv6;

		// Token: 0x04000218 RID: 536
		private IPEndPoint _bufferEndPointv4;

		// Token: 0x04000219 RID: 537
		private IPEndPoint _bufferEndPointv6;

		// Token: 0x0400021A RID: 538
		private readonly NetManager _listener;

		// Token: 0x0400021B RID: 539
		private const int SioUdpConnreset = -1744830452;

		// Token: 0x0400021C RID: 540
		private static readonly IPAddress MulticastAddressV6 = IPAddress.Parse("ff02::1");

		// Token: 0x0400021D RID: 541
		internal static readonly bool IPv6Support = Socket.OSSupportsIPv6;

		// Token: 0x0400021F RID: 543
		public volatile bool IsRunning;
	}
}
