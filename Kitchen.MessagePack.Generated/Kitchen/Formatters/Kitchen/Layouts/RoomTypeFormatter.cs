using System;
using Kitchen.Layouts;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen.Layouts
{
	// Token: 0x020000FF RID: 255
	public sealed class RoomTypeFormatter : IMessagePackFormatter<RoomType>, IMessagePackFormatter
	{
		// Token: 0x060002F4 RID: 756 RVA: 0x0001526D File Offset: 0x0001346D
		public void Serialize(ref MessagePackWriter writer, RoomType value, MessagePackSerializerOptions options)
		{
			writer.Write((int)value);
		}

		// Token: 0x060002F5 RID: 757 RVA: 0x00015276 File Offset: 0x00013476
		public RoomType Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			return (RoomType)reader.ReadInt32();
		}
	}
}
