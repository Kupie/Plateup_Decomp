using System;
using Kitchen.NetworkSupport;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen.NetworkSupport
{
	// Token: 0x020000F9 RID: 249
	public sealed class ConnectionTypeFormatter : IMessagePackFormatter<ConnectionType>, IMessagePackFormatter
	{
		// Token: 0x060002E2 RID: 738 RVA: 0x00014FA9 File Offset: 0x000131A9
		public void Serialize(ref MessagePackWriter writer, ConnectionType value, MessagePackSerializerOptions options)
		{
			writer.Write((int)value);
		}

		// Token: 0x060002E3 RID: 739 RVA: 0x00014FB2 File Offset: 0x000131B2
		public ConnectionType Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			return (ConnectionType)reader.ReadInt32();
		}
	}
}
