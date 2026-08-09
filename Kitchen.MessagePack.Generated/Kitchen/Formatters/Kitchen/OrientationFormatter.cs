using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x02000097 RID: 151
	public sealed class OrientationFormatter : IMessagePackFormatter<Orientation>, IMessagePackFormatter
	{
		// Token: 0x060001BC RID: 444 RVA: 0x0001045D File Offset: 0x0000E65D
		public void Serialize(ref MessagePackWriter writer, Orientation value, MessagePackSerializerOptions options)
		{
			writer.Write((int)value);
		}

		// Token: 0x060001BD RID: 445 RVA: 0x00010466 File Offset: 0x0000E666
		public Orientation Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			return (Orientation)reader.ReadInt32();
		}
	}
}
