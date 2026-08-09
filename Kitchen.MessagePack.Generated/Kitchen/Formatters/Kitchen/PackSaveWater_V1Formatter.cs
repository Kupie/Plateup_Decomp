using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x020000A7 RID: 167
	public sealed class PackSaveWater_V1Formatter : IMessagePackFormatter<PackSaveWater.V1>, IMessagePackFormatter
	{
		// Token: 0x060001EC RID: 492 RVA: 0x00011297 File Offset: 0x0000F497
		public void Serialize(ref MessagePackWriter writer, PackSaveWater.V1 value, MessagePackSerializerOptions options)
		{
			writer.WriteArrayHeader(1);
			writer.Write(value.Water);
		}

		// Token: 0x060001ED RID: 493 RVA: 0x000112AC File Offset: 0x0000F4AC
		public PackSaveWater.V1 Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			int num = reader.ReadArrayHeader();
			PackSaveWater.V1 v = default(PackSaveWater.V1);
			for (int i = 0; i < num; i++)
			{
				if (i == 0)
				{
					v.Water = reader.ReadInt32();
				}
				else
				{
					reader.Skip();
				}
			}
			int depth = reader.Depth;
			reader.Depth = depth - 1;
			return v;
		}
	}
}
