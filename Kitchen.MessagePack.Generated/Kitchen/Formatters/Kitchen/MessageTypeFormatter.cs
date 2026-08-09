using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x0200008D RID: 141
	public sealed class MessageTypeFormatter : IMessagePackFormatter<MessageType>, IMessagePackFormatter
	{
		// Token: 0x0600019E RID: 414 RVA: 0x0000FC63 File Offset: 0x0000DE63
		public void Serialize(ref MessagePackWriter writer, MessageType value, MessagePackSerializerOptions options)
		{
			writer.Write((int)value);
		}

		// Token: 0x0600019F RID: 415 RVA: 0x0000FC6C File Offset: 0x0000DE6C
		public MessageType Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			return (MessageType)reader.ReadInt32();
		}
	}
}
