using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x020000C4 RID: 196
	public sealed class SaveResearch_V1Formatter : IMessagePackFormatter<SaveResearch.V1>, IMessagePackFormatter
	{
		// Token: 0x06000243 RID: 579 RVA: 0x00012A51 File Offset: 0x00010C51
		public void Serialize(ref MessagePackWriter writer, SaveResearch.V1 value, MessagePackSerializerOptions options)
		{
			writer.WriteArrayHeader(2);
			writer.Write(value.ID);
			writer.Write(value.ResearchProvided);
		}

		// Token: 0x06000244 RID: 580 RVA: 0x00012A74 File Offset: 0x00010C74
		public SaveResearch.V1 Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			int num = reader.ReadArrayHeader();
			SaveResearch.V1 v = default(SaveResearch.V1);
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
						v.ResearchProvided = reader.ReadInt32();
					}
				}
				else
				{
					v.ID = reader.ReadInt32();
				}
			}
			int depth = reader.Depth;
			reader.Depth = depth - 1;
			return v;
		}
	}
}
