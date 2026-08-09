using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x020000F0 RID: 240
	public sealed class ViewModeFormatter : IMessagePackFormatter<ViewMode>, IMessagePackFormatter
	{
		// Token: 0x060002C7 RID: 711 RVA: 0x00014BB8 File Offset: 0x00012DB8
		public void Serialize(ref MessagePackWriter writer, ViewMode value, MessagePackSerializerOptions options)
		{
			writer.Write((int)value);
		}

		// Token: 0x060002C8 RID: 712 RVA: 0x00014BC1 File Offset: 0x00012DC1
		public ViewMode Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			return (ViewMode)reader.ReadInt32();
		}
	}
}
