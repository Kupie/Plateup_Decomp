using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x02000055 RID: 85
	public sealed class FixedDishReasonFormatter : IMessagePackFormatter<FixedDishReason>, IMessagePackFormatter
	{
		// Token: 0x060000F6 RID: 246 RVA: 0x00008471 File Offset: 0x00006671
		public void Serialize(ref MessagePackWriter writer, FixedDishReason value, MessagePackSerializerOptions options)
		{
			writer.Write((int)value);
		}

		// Token: 0x060000F7 RID: 247 RVA: 0x0000847A File Offset: 0x0000667A
		public FixedDishReason Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			return (FixedDishReason)reader.ReadInt32();
		}
	}
}
