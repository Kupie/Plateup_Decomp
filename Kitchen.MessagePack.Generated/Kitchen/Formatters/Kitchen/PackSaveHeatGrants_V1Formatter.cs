using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x020000A0 RID: 160
	public sealed class PackSaveHeatGrants_V1Formatter : IMessagePackFormatter<PackSaveHeatGrants.V1>, IMessagePackFormatter
	{
		// Token: 0x060001D7 RID: 471 RVA: 0x00010BBD File Offset: 0x0000EDBD
		public void Serialize(ref MessagePackWriter writer, PackSaveHeatGrants.V1 value, MessagePackSerializerOptions options)
		{
			writer.WriteArrayHeader(2);
			writer.Write(value.Dish);
			writer.Write(value.Level);
		}

		// Token: 0x060001D8 RID: 472 RVA: 0x00010BE0 File Offset: 0x0000EDE0
		public PackSaveHeatGrants.V1 Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			int num = reader.ReadArrayHeader();
			PackSaveHeatGrants.V1 v = default(PackSaveHeatGrants.V1);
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
						v.Level = reader.ReadInt32();
					}
				}
				else
				{
					v.Dish = reader.ReadInt32();
				}
			}
			int depth = reader.Depth;
			reader.Depth = depth - 1;
			return v;
		}
	}
}
