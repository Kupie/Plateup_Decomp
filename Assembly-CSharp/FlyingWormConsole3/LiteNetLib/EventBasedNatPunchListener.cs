using System;
using System.Net;

namespace FlyingWormConsole3.LiteNetLib
{
	// Token: 0x0200002E RID: 46
	public class EventBasedNatPunchListener : INatPunchListener
	{
		// Token: 0x1400000A RID: 10
		// (add) Token: 0x0600011A RID: 282 RVA: 0x00006580 File Offset: 0x00004780
		// (remove) Token: 0x0600011B RID: 283 RVA: 0x000065B8 File Offset: 0x000047B8
		public event EventBasedNatPunchListener.OnNatIntroductionRequest NatIntroductionRequest;

		// Token: 0x1400000B RID: 11
		// (add) Token: 0x0600011C RID: 284 RVA: 0x000065F0 File Offset: 0x000047F0
		// (remove) Token: 0x0600011D RID: 285 RVA: 0x00006628 File Offset: 0x00004828
		public event EventBasedNatPunchListener.OnNatIntroductionSuccess NatIntroductionSuccess;

		// Token: 0x0600011E RID: 286 RVA: 0x0000665D File Offset: 0x0000485D
		void INatPunchListener.OnNatIntroductionRequest(IPEndPoint localEndPoint, IPEndPoint remoteEndPoint, string token)
		{
			if (this.NatIntroductionRequest != null)
			{
				this.NatIntroductionRequest(localEndPoint, remoteEndPoint, token);
			}
		}

		// Token: 0x0600011F RID: 287 RVA: 0x00006675 File Offset: 0x00004875
		void INatPunchListener.OnNatIntroductionSuccess(IPEndPoint targetEndPoint, NatAddressType type, string token)
		{
			if (this.NatIntroductionSuccess != null)
			{
				this.NatIntroductionSuccess(targetEndPoint, type, token);
			}
		}

		// Token: 0x02000072 RID: 114
		// (Invoke) Token: 0x06000379 RID: 889
		public delegate void OnNatIntroductionRequest(IPEndPoint localEndPoint, IPEndPoint remoteEndPoint, string token);

		// Token: 0x02000073 RID: 115
		// (Invoke) Token: 0x0600037D RID: 893
		public delegate void OnNatIntroductionSuccess(IPEndPoint targetEndPoint, NatAddressType type, string token);
	}
}
