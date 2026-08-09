using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x020000A1 RID: 161
	public sealed class PackSaveLevel_V1Formatter : IMessagePackFormatter<PackSaveLevel.V1>, IMessagePackFormatter
	{
		// Token: 0x060001DA RID: 474 RVA: 0x00010C6D File Offset: 0x0000EE6D
		public void Serialize(ref MessagePackWriter writer, PackSaveLevel.V1 value, MessagePackSerializerOptions options)
		{
			writer.WriteArrayHeader(2);
			writer.Write(value.Level);
			writer.Write(value.ExpProgress);
		}

		// Token: 0x060001DB RID: 475 RVA: 0x00010C90 File Offset: 0x0000EE90
		public PackSaveLevel.V1 Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			int num = reader.ReadArrayHeader();
			PackSaveLevel.V1 v = default(PackSaveLevel.V1);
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
						v.ExpProgress = reader.ReadInt32();
					}
				}
				else
				{
					v.Level = reader.ReadInt32();
				}
			}
			int depth = reader.Depth;
			reader.Depth = depth - 1;
			return v;
		}
	}
}
