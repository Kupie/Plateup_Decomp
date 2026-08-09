using System;
using Kitchen.Layouts;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen.Layouts
{
	// Token: 0x020000FD RID: 253
	public sealed class LayoutPositionFormatter : IMessagePackFormatter<LayoutPosition>, IMessagePackFormatter
	{
		// Token: 0x060002EE RID: 750 RVA: 0x000150FC File Offset: 0x000132FC
		public void Serialize(ref MessagePackWriter writer, LayoutPosition value, MessagePackSerializerOptions options)
		{
			writer.WriteArrayHeader(2);
			writer.Write(value.x);
			writer.Write(value.y);
		}

		// Token: 0x060002EF RID: 751 RVA: 0x00015120 File Offset: 0x00013320
		public LayoutPosition Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			int num = reader.ReadArrayHeader();
			int num2 = 0;
			int num3 = 0;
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
						num3 = reader.ReadInt32();
					}
				}
				else
				{
					num2 = reader.ReadInt32();
				}
			}
			LayoutPosition layoutPosition = new LayoutPosition(num2, num3);
			int depth = reader.Depth;
			reader.Depth = depth - 1;
			return layoutPosition;
		}
	}
}
