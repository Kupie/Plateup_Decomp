using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x0200008B RID: 139
	public sealed class LossReasonFormatter : IMessagePackFormatter<LossReason>, IMessagePackFormatter
	{
		// Token: 0x06000198 RID: 408 RVA: 0x0000FB59 File Offset: 0x0000DD59
		public void Serialize(ref MessagePackWriter writer, LossReason value, MessagePackSerializerOptions options)
		{
			writer.Write((int)value);
		}

		// Token: 0x06000199 RID: 409 RVA: 0x0000FB62 File Offset: 0x0000DD62
		public LossReason Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			return (LossReason)reader.ReadInt32();
		}
	}
}
