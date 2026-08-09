using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x02000032 RID: 50
	public sealed class CommandTypeFormatter : IMessagePackFormatter<CommandType>, IMessagePackFormatter
	{
		// Token: 0x0600008D RID: 141 RVA: 0x000066B8 File Offset: 0x000048B8
		public void Serialize(ref MessagePackWriter writer, CommandType value, MessagePackSerializerOptions options)
		{
			writer.Write((int)value);
		}

		// Token: 0x0600008E RID: 142 RVA: 0x000066C1 File Offset: 0x000048C1
		public CommandType Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			return (CommandType)reader.ReadInt32();
		}
	}
}
