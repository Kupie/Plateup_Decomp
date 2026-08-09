using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x0200005B RID: 91
	public sealed class GenericChoiceDecisionFormatter : IMessagePackFormatter<GenericChoiceDecision>, IMessagePackFormatter
	{
		// Token: 0x06000108 RID: 264 RVA: 0x0000891F File Offset: 0x00006B1F
		public void Serialize(ref MessagePackWriter writer, GenericChoiceDecision value, MessagePackSerializerOptions options)
		{
			writer.Write((int)value);
		}

		// Token: 0x06000109 RID: 265 RVA: 0x00008928 File Offset: 0x00006B28
		public GenericChoiceDecision Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			return (GenericChoiceDecision)reader.ReadInt32();
		}
	}
}
