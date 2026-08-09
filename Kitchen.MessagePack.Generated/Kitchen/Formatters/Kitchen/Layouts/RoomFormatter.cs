using System;
using Kitchen.Layouts;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen.Layouts
{
	// Token: 0x020000FE RID: 254
	public sealed class RoomFormatter : IMessagePackFormatter<Room>, IMessagePackFormatter
	{
		// Token: 0x060002F1 RID: 753 RVA: 0x000151A5 File Offset: 0x000133A5
		public void Serialize(ref MessagePackWriter writer, Room value, MessagePackSerializerOptions options)
		{
			IFormatterResolver resolver = options.Resolver;
			writer.WriteArrayHeader(2);
			writer.Write(value.ID);
			resolver.GetFormatterWithVerify<RoomType>().Serialize(ref writer, value.Type, options);
		}

		// Token: 0x060002F2 RID: 754 RVA: 0x000151D4 File Offset: 0x000133D4
		public Room Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			IFormatterResolver resolver = options.Resolver;
			int num = reader.ReadArrayHeader();
			int num2 = 0;
			RoomType roomType = RoomType.NoRoom;
			for (int i = 0; i < num; i++)
			{
				if (i != 0)
				{
					if (i != 1)
					{
						reader.Skip();
					}
					else
					{
						roomType = resolver.GetFormatterWithVerify<RoomType>().Deserialize(ref reader, options);
					}
				}
				else
				{
					num2 = reader.ReadInt32();
				}
			}
			Room room = new Room(num2, roomType);
			int depth = reader.Depth;
			reader.Depth = depth - 1;
			return room;
		}
	}
}
