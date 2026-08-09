using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x0200005C RID: 92
	public sealed class GenericChoiceTypeFormatter : IMessagePackFormatter<GenericChoiceType>, IMessagePackFormatter
	{
		// Token: 0x0600010B RID: 267 RVA: 0x00008938 File Offset: 0x00006B38
		public void Serialize(ref MessagePackWriter writer, GenericChoiceType value, MessagePackSerializerOptions options)
		{
			writer.Write((int)value);
		}

		// Token: 0x0600010C RID: 268 RVA: 0x00008941 File Offset: 0x00006B41
		public GenericChoiceType Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			return (GenericChoiceType)reader.ReadInt32();
		}
	}
}
