using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x020000F1 RID: 241
	public sealed class ViewTypeFormatter : IMessagePackFormatter<ViewType>, IMessagePackFormatter
	{
		// Token: 0x060002CA RID: 714 RVA: 0x00014BD1 File Offset: 0x00012DD1
		public void Serialize(ref MessagePackWriter writer, ViewType value, MessagePackSerializerOptions options)
		{
			writer.Write((int)value);
		}

		// Token: 0x060002CB RID: 715 RVA: 0x00014BDA File Offset: 0x00012DDA
		public ViewType Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			return (ViewType)reader.ReadInt32();
		}
	}
}
