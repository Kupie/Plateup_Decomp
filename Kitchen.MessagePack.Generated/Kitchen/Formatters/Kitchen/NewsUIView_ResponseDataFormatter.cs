using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x02000093 RID: 147
	public sealed class NewsUIView_ResponseDataFormatter : IMessagePackFormatter<NewsUIView.ResponseData>, IMessagePackFormatter
	{
		// Token: 0x060001B0 RID: 432 RVA: 0x00010115 File Offset: 0x0000E315
		public void Serialize(ref MessagePackWriter writer, NewsUIView.ResponseData value, MessagePackSerializerOptions options)
		{
			writer.WriteArrayHeader(2);
			writer.Write(value.RequestNextItem);
			writer.Write(value.RequestPrevItem);
		}

		// Token: 0x060001B1 RID: 433 RVA: 0x00010138 File Offset: 0x0000E338
		public NewsUIView.ResponseData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			int num = reader.ReadArrayHeader();
			NewsUIView.ResponseData responseData = default(NewsUIView.ResponseData);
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
						responseData.RequestPrevItem = reader.ReadBoolean();
					}
				}
				else
				{
					responseData.RequestNextItem = reader.ReadBoolean();
				}
			}
			int depth = reader.Depth;
			reader.Depth = depth - 1;
			return responseData;
		}
	}
}
