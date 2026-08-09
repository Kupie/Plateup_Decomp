using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x0200009D RID: 157
	public sealed class PackSaveCompost_V1Formatter : IMessagePackFormatter<PackSaveCompost.V1>, IMessagePackFormatter
	{
		// Token: 0x060001CE RID: 462 RVA: 0x0001098C File Offset: 0x0000EB8C
		public void Serialize(ref MessagePackWriter writer, PackSaveCompost.V1 value, MessagePackSerializerOptions options)
		{
			writer.WriteArrayHeader(1);
			writer.Write(value.Compost);
		}

		// Token: 0x060001CF RID: 463 RVA: 0x000109A4 File Offset: 0x0000EBA4
		public PackSaveCompost.V1 Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			int num = reader.ReadArrayHeader();
			PackSaveCompost.V1 v = default(PackSaveCompost.V1);
			for (int i = 0; i < num; i++)
			{
				if (i == 0)
				{
					v.Compost = reader.ReadInt32();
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
