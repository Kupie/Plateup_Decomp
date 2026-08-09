using System;
using Controllers;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Controllers
{
	// Token: 0x02000114 RID: 276
	public sealed class SerializableVector2Formatter : IMessagePackFormatter<SerializableVector2>, IMessagePackFormatter
	{
		// Token: 0x06000333 RID: 819 RVA: 0x00015D31 File Offset: 0x00013F31
		public void Serialize(ref MessagePackWriter writer, SerializableVector2 value, MessagePackSerializerOptions options)
		{
			writer.WriteArrayHeader(2);
			writer.Write(value.x);
			writer.Write(value.y);
		}

		// Token: 0x06000334 RID: 820 RVA: 0x00015D54 File Offset: 0x00013F54
		public SerializableVector2 Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			int num = reader.ReadArrayHeader();
			SerializableVector2 serializableVector = default(SerializableVector2);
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
						serializableVector.y = reader.ReadSingle();
					}
				}
				else
				{
					serializableVector.x = reader.ReadSingle();
				}
			}
			int depth = reader.Depth;
			reader.Depth = depth - 1;
			return serializableVector;
		}
	}
}
