using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x020000D5 RID: 213
	public sealed class SplittableItemView_ViewDataFormatter : IMessagePackFormatter<SplittableItemView.ViewData>, IMessagePackFormatter
	{
		// Token: 0x06000276 RID: 630 RVA: 0x00013707 File Offset: 0x00011907
		public void Serialize(ref MessagePackWriter writer, SplittableItemView.ViewData value, MessagePackSerializerOptions options)
		{
			writer.WriteArrayHeader(2);
			writer.Write(value.Remaining);
			writer.Write(value.Total);
		}

		// Token: 0x06000277 RID: 631 RVA: 0x00013728 File Offset: 0x00011928
		public SplittableItemView.ViewData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			int num = reader.ReadArrayHeader();
			SplittableItemView.ViewData viewData = default(SplittableItemView.ViewData);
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
						viewData.Total = reader.ReadInt32();
					}
				}
				else
				{
					viewData.Remaining = reader.ReadInt32();
				}
			}
			int depth = reader.Depth;
			reader.Depth = depth - 1;
			return viewData;
		}
	}
}
