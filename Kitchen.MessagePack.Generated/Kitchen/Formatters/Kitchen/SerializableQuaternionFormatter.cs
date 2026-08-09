using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x020000CD RID: 205
	public sealed class SerializableQuaternionFormatter : IMessagePackFormatter<SerializableQuaternion>, IMessagePackFormatter
	{
		// Token: 0x0600025E RID: 606 RVA: 0x00013088 File Offset: 0x00011288
		public void Serialize(ref MessagePackWriter writer, SerializableQuaternion value, MessagePackSerializerOptions options)
		{
			writer.WriteArrayHeader(4);
			writer.Write(value.x);
			writer.Write(value.y);
			writer.Write(value.z);
			writer.Write(value.w);
		}

		// Token: 0x0600025F RID: 607 RVA: 0x000130C4 File Offset: 0x000112C4
		public SerializableQuaternion Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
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
			SerializableQuaternion serializableQuaternion = new SerializableQuaternion(num2, num3, num4, num5);
			int depth = reader.Depth;
			reader.Depth = depth - 1;
			return serializableQuaternion;
		}
	}
}
