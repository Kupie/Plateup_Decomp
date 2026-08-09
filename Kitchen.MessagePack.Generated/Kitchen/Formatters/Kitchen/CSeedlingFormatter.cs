using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x0200002B RID: 43
	public sealed class CSeedlingFormatter : IMessagePackFormatter<CSeedling>, IMessagePackFormatter
	{
		// Token: 0x06000078 RID: 120 RVA: 0x0000615A File Offset: 0x0000435A
		public void Serialize(ref MessagePackWriter writer, CSeedling value, MessagePackSerializerOptions options)
		{
			writer.WriteArrayHeader(2);
			writer.Write(value.Stage);
			writer.Write(value.HasCompost);
		}

		// Token: 0x06000079 RID: 121 RVA: 0x0000617C File Offset: 0x0000437C
		public CSeedling Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			int num = reader.ReadArrayHeader();
			CSeedling cseedling = default(CSeedling);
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
						cseedling.HasCompost = reader.ReadBoolean();
					}
				}
				else
				{
					cseedling.Stage = reader.ReadInt32();
				}
			}
			int depth = reader.Depth;
			reader.Depth = depth - 1;
			return cseedling;
		}
	}
}
