using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x020000EF RID: 239
	public sealed class ViewIdentifierFormatter : IMessagePackFormatter<ViewIdentifier>, IMessagePackFormatter
	{
		// Token: 0x060002C4 RID: 708 RVA: 0x00014B29 File Offset: 0x00012D29
		public void Serialize(ref MessagePackWriter writer, ViewIdentifier value, MessagePackSerializerOptions options)
		{
			writer.WriteArrayHeader(1);
			writer.Write(value.Identifier);
		}

		// Token: 0x060002C5 RID: 709 RVA: 0x00014B40 File Offset: 0x00012D40
		public ViewIdentifier Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			int num = reader.ReadArrayHeader();
			ViewIdentifier viewIdentifier = default(ViewIdentifier);
			for (int i = 0; i < num; i++)
			{
				if (i == 0)
				{
					viewIdentifier.Identifier = reader.ReadInt32();
				}
				else
				{
					reader.Skip();
				}
			}
			int depth = reader.Depth;
			reader.Depth = depth - 1;
			return viewIdentifier;
		}
	}
}
