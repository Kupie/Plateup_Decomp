using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x020000C3 RID: 195
	public sealed class SaveLevel_V1Formatter : IMessagePackFormatter<SaveLevel.V1>, IMessagePackFormatter
	{
		// Token: 0x06000240 RID: 576 RVA: 0x000129A3 File Offset: 0x00010BA3
		public void Serialize(ref MessagePackWriter writer, SaveLevel.V1 value, MessagePackSerializerOptions options)
		{
			writer.WriteArrayHeader(2);
			writer.Write(value.Level);
			writer.Write(value.ExpProgress);
		}

		// Token: 0x06000241 RID: 577 RVA: 0x000129C4 File Offset: 0x00010BC4
		public SaveLevel.V1 Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			int num = reader.ReadArrayHeader();
			SaveLevel.V1 v = default(SaveLevel.V1);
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
