using System;
using System.Net;

namespace FlyingWormConsole3.LiteNetLib
{
	// Token: 0x0200002D RID: 45
	public interface INatPunchListener
	{
		// Token: 0x06000118 RID: 280
		void OnNatIntroductionRequest(IPEndPoint localEndPoint, IPEndPoint remoteEndPoint, string token);

		// Token: 0x06000119 RID: 281
		void OnNatIntroductionSuccess(IPEndPoint targetEndPoint, NatAddressType type, string token);
	}
}
