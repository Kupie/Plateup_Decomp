using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x020000F2 RID: 242
	public sealed class WarningLevelFormatter : IMessagePackFormatter<WarningLevel>, IMessagePackFormatter
	{
		// Token: 0x060002CD RID: 717 RVA: 0x00014BEA File Offset: 0x00012DEA
		public void Serialize(ref MessagePackWriter writer, WarningLevel value, MessagePackSerializerOptions options)
		{
			writer.Write((int)value);
		}

		// Token: 0x060002CE RID: 718 RVA: 0x00014BF3 File Offset: 0x00012DF3
		public WarningLevel Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			return (WarningLevel)reader.ReadInt32();
		}
	}
}
