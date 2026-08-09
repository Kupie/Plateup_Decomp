using System;
using Controllers;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Controllers
{
	// Token: 0x02000115 RID: 277
	public sealed class SourceIdentifierFormatter : IMessagePackFormatter<SourceIdentifier>, IMessagePackFormatter
	{
		// Token: 0x06000336 RID: 822 RVA: 0x00015DE1 File Offset: 0x00013FE1
		public void Serialize(ref MessagePackWriter writer, SourceIdentifier value, MessagePackSerializerOptions options)
		{
			writer.WriteArrayHeader(1);
			writer.Write(value.Value);
		}

		// Token: 0x06000337 RID: 823 RVA: 0x00015DF8 File Offset: 0x00013FF8
		public SourceIdentifier Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			int num = reader.ReadArrayHeader();
			SourceIdentifier sourceIdentifier = default(SourceIdentifier);
			for (int i = 0; i < num; i++)
			{
				if (i == 0)
				{
					sourceIdentifier.Value = reader.ReadInt32();
				}
				else
				{
					reader.Skip();
				}
			}
			int depth = reader.Depth;
			reader.Depth = depth - 1;
			return sourceIdentifier;
		}
	}
}
