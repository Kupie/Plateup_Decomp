using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x020000CE RID: 206
	public sealed class SerializableVector3Formatter : IMessagePackFormatter<SerializableVector3>, IMessagePackFormatter
	{
		// Token: 0x06000261 RID: 609 RVA: 0x00013188 File Offset: 0x00011388
		public void Serialize(ref MessagePackWriter writer, SerializableVector3 value, MessagePackSerializerOptions options)
		{
			writer.WriteArrayHeader(3);
			writer.Write(value.x);
			writer.Write(value.y);
			writer.Write(value.z);
		}

		// Token: 0x06000262 RID: 610 RVA: 0x000131B8 File Offset: 0x000113B8
		public SerializableVector3 Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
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
				default:
					reader.Skip();
					break;
				}
			}
			SerializableVector3 serializableVector = new SerializableVector3(num2, num3, num4);
			int depth = reader.Depth;
			reader.Depth = depth - 1;
			return serializableVector;
		}
	}
}
