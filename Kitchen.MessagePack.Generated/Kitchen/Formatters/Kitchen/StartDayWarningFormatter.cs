using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x020000D8 RID: 216
	public sealed class StartDayWarningFormatter : IMessagePackFormatter<StartDayWarning>, IMessagePackFormatter
	{
		// Token: 0x0600027F RID: 639 RVA: 0x00013911 File Offset: 0x00011B11
		public void Serialize(ref MessagePackWriter writer, StartDayWarning value, MessagePackSerializerOptions options)
		{
			writer.Write((int)value);
		}

		// Token: 0x06000280 RID: 640 RVA: 0x0001391A File Offset: 0x00011B1A
		public StartDayWarning Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			return (StartDayWarning)reader.ReadInt32();
		}
	}
}
