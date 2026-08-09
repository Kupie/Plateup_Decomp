using System;

namespace FlyingWormConsole3.LiteNetLib
{
	// Token: 0x02000035 RID: 53
	public interface INetLogger
	{
		// Token: 0x0600012F RID: 303
		void WriteNet(NetLogLevel level, string str, params object[] args);
	}
}
