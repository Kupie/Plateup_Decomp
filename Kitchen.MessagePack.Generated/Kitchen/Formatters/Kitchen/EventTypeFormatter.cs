using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x02000053 RID: 83
	public sealed class EventTypeFormatter : IMessagePackFormatter<EventType>, IMessagePackFormatter
	{
		// Token: 0x060000F0 RID: 240 RVA: 0x000083A4 File Offset: 0x000065A4
		public void Serialize(ref MessagePackWriter writer, EventType value, MessagePackSerializerOptions options)
		{
			writer.Write((int)value);
		}

		// Token: 0x060000F1 RID: 241 RVA: 0x000083AD File Offset: 0x000065AD
		public EventType Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			return (EventType)reader.ReadInt32();
		}
	}
}
