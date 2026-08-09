using System;
using System.Collections.Generic;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;

namespace FlyingWormConsole3.LiteNetLib
{
	// Token: 0x02000048 RID: 72
	public static class NetUtils
	{
		// Token: 0x06000200 RID: 512 RVA: 0x0000AE3D File Offset: 0x0000903D
		public static IPEndPoint MakeEndPoint(string hostStr, int port)
		{
			return new IPEndPoint(NetUtils.ResolveAddress(hostStr), port);
		}

		// Token: 0x06000201 RID: 513 RVA: 0x0000AE4C File Offset: 0x0000904C
		public static IPAddress ResolveAddress(string hostStr)
		{
			if (hostStr == "localhost")
			{
				return IPAddress.Loopback;
			}
			IPAddress ipaddress;
			if (!IPAddress.TryParse(hostStr, out ipaddress))
			{
				if (NetSocket.IPv6Support)
				{
					ipaddress = NetUtils.ResolveAddress(hostStr, AddressFamily.InterNetworkV6);
				}
				if (ipaddress == null)
				{
					ipaddress = NetUtils.ResolveAddress(hostStr, AddressFamily.InterNetwork);
				}
			}
			if (ipaddress == null)
			{
				throw new ArgumentException("Invalid address: " + hostStr);
			}
			return ipaddress;
		}

		// Token: 0x06000202 RID: 514 RVA: 0x0000AEA8 File Offset: 0x000090A8
		public static IPAddress ResolveAddress(string hostStr, AddressFamily addressFamily)
		{
			foreach (IPAddress ipaddress in Dns.GetHostEntry(hostStr).AddressList)
			{
				if (ipaddress.AddressFamily == addressFamily)
				{
					return ipaddress;
				}
			}
			return null;
		}

		// Token: 0x06000203 RID: 515 RVA: 0x0000AEDF File Offset: 0x000090DF
		public static List<string> GetLocalIpList(LocalAddrType addrType)
		{
			List<string> list = new List<string>();
			NetUtils.GetLocalIpList(list, addrType);
			return list;
		}

		// Token: 0x06000204 RID: 516 RVA: 0x0000AEF0 File Offset: 0x000090F0
		public static void GetLocalIpList(IList<string> targetList, LocalAddrType addrType)
		{
			bool flag = (addrType & LocalAddrType.IPv4) == LocalAddrType.IPv4;
			bool flag2 = (addrType & LocalAddrType.IPv6) == LocalAddrType.IPv6;
			try
			{
				foreach (NetworkInterface networkInterface in NetworkInterface.GetAllNetworkInterfaces())
				{
					if (networkInterface.NetworkInterfaceType != NetworkInterfaceType.Loopback && networkInterface.OperationalStatus == OperationalStatus.Up)
					{
						IPInterfaceProperties ipproperties = networkInterface.GetIPProperties();
						if (ipproperties.GatewayAddresses.Count != 0)
						{
							foreach (UnicastIPAddressInformation unicastIPAddressInformation in ipproperties.UnicastAddresses)
							{
								IPAddress address = unicastIPAddressInformation.Address;
								if ((flag && address.AddressFamily == AddressFamily.InterNetwork) || (flag2 && address.AddressFamily == AddressFamily.InterNetworkV6))
								{
									targetList.Add(address.ToString());
								}
							}
						}
					}
				}
			}
			catch
			{
			}
			if (targetList.Count == 0)
			{
				foreach (IPAddress ipaddress in Dns.GetHostEntry(Dns.GetHostName()).AddressList)
				{
					if ((flag && ipaddress.AddressFamily == AddressFamily.InterNetwork) || (flag2 && ipaddress.AddressFamily == AddressFamily.InterNetworkV6))
					{
						targetList.Add(ipaddress.ToString());
					}
				}
			}
			if (targetList.Count == 0)
			{
				if (flag)
				{
					targetList.Add("127.0.0.1");
				}
				if (flag2)
				{
					targetList.Add("::1");
				}
			}
		}

		// Token: 0x06000205 RID: 517 RVA: 0x0000B050 File Offset: 0x00009250
		public static string GetLocalIp(LocalAddrType addrType)
		{
			List<string> ipList = NetUtils.IpList;
			string text;
			lock (ipList)
			{
				NetUtils.IpList.Clear();
				NetUtils.GetLocalIpList(NetUtils.IpList, addrType);
				text = ((NetUtils.IpList.Count == 0) ? string.Empty : NetUtils.IpList[0]);
			}
			return text;
		}

		// Token: 0x06000206 RID: 518 RVA: 0x0000B0C0 File Offset: 0x000092C0
		internal static void PrintInterfaceInfos()
		{
			try
			{
				NetworkInterface[] allNetworkInterfaces = NetworkInterface.GetAllNetworkInterfaces();
				for (int i = 0; i < allNetworkInterfaces.Length; i++)
				{
					foreach (UnicastIPAddressInformation unicastIPAddressInformation in allNetworkInterfaces[i].GetIPProperties().UnicastAddresses)
					{
						if (unicastIPAddressInformation.Address.AddressFamily != AddressFamily.InterNetwork)
						{
							AddressFamily addressFamily = unicastIPAddressInformation.Address.AddressFamily;
						}
					}
				}
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x06000207 RID: 519 RVA: 0x0000B150 File Offset: 0x00009350
		internal static int RelativeSequenceNumber(int number, int expected)
		{
			return (number - expected + 32768 + 16384) % 32768 - 16384;
		}

		// Token: 0x04000229 RID: 553
		private static readonly List<string> IpList = new List<string>();
	}
}
