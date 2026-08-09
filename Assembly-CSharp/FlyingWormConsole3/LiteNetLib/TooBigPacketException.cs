using System;

namespace FlyingWormConsole3.LiteNetLib
{
	// Token: 0x02000033 RID: 51
	public class TooBigPacketException : InvalidPacketException
	{
		// Token: 0x0600012E RID: 302 RVA: 0x00006B49 File Offset: 0x00004D49
		public TooBigPacketException(string message)
			: base(message)
		{
		}
	}
}
