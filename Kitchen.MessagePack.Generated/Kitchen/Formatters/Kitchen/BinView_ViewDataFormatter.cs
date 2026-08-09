using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x02000016 RID: 22
	public sealed class BinView_ViewDataFormatter : IMessagePackFormatter<BinView.ViewData>, IMessagePackFormatter
	{
		// Token: 0x06000039 RID: 57 RVA: 0x00005058 File Offset: 0x00003258
		public void Serialize(ref MessagePackWriter writer, BinView.ViewData value, MessagePackSerializerOptions options)
		{
			writer.WriteArrayHeader(2);
			writer.Write(value.Current);
			writer.Write(value.Capacity);
		}

		// Token: 0x0600003A RID: 58 RVA: 0x0000507C File Offset: 0x0000327C
		public BinView.ViewData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			int num = reader.ReadArrayHeader();
			BinView.ViewData viewData = default(BinView.ViewData);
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
						viewData.Capacity = reader.ReadInt32();
					}
				}
				else
				{
					viewData.Current = reader.ReadInt32();
				}
			}
			int depth = reader.Depth;
			reader.Depth = depth - 1;
			return viewData;
		}
	}
}
