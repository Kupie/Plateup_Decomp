using System;

namespace FlyingWormConsole3.LiteNetLib.Utils
{
	// Token: 0x0200004D RID: 77
	public interface INetSerializable
	{
		// Token: 0x0600021D RID: 541
		void Serialize(NetDataWriter writer);

		// Token: 0x0600021E RID: 542
		void Deserialize(NetDataReader reader);
	}
}
