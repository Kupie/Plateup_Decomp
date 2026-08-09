using System;
using FlyingWormConsole3.LiteNetLib.Utils;

namespace FlyingWormConsole3.LiteNetLib
{
	// Token: 0x0200002A RID: 42
	public interface INtpEventListener
	{
		// Token: 0x060000F2 RID: 242
		void OnNtpResponse(NtpPacket packet);
	}
}
