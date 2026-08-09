using System;

namespace FlyingWormConsole3.LiteNetLib
{
	// Token: 0x02000029 RID: 41
	public interface IDeliveryEventListener
	{
		// Token: 0x060000F1 RID: 241
		void OnMessageDelivered(NetPeer peer, object userData);
	}
}
