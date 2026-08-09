using System;

namespace FlyingWormConsole3.LiteNetLib
{
	// Token: 0x02000032 RID: 50
	public class InvalidPacketException : ArgumentException
	{
		// Token: 0x0600012D RID: 301 RVA: 0x00006B40 File Offset: 0x00004D40
		public InvalidPacketException(string message)
			: base(message)
		{
		}
	}
}
