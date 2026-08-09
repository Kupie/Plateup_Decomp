using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x020000CC RID: 204
	public sealed class SerializableColorFormatter : IMessagePackFormatter<SerializableColor>, IMessagePackFormatter
	{
		// Token: 0x0600025B RID: 603 RVA: 0x00012F8B File Offset: 0x0001118B
		public void Serialize(ref MessagePackWriter writer, SerializableColor value, MessagePackSerializerOptions options)
		{
			writer.WriteArrayHeader(4);
			writer.Write(value.r);
			writer.Write(value.g);
			writer.Write(value.b);
			writer.Write(value.a);
		}

		// Token: 0x0600025C RID: 604 RVA: 0x00012FC4 File Offset: 0x000111C4
		public SerializableColor Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			int num = reader.ReadArrayHeader();
			float num2 = 0f;
			float num3 = 0f;
			float num4 = 0f;
			float num5 = 0f;
			for (int i = 0; i < num; i++)
			{
				switch (i)
				{
				case 0:
					num2 = reader.ReadSingle();
					break;
				case 1:
					num3 = reader.ReadSingle();
					break;
				case 2:
					num4 = reader.ReadSingle();
					break;
				case 3:
					num5 = reader.ReadSingle();
					break;
				default:
					reader.Skip();
					break;
				}
			}
			SerializableColor serializableColor = new SerializableColor(num2, num3, num4, num5);
			int depth = reader.Depth;
			reader.Depth = depth - 1;
			return serializableColor;
		}
	}
}
