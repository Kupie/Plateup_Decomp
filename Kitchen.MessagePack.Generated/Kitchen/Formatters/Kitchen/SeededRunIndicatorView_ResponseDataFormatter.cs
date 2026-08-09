using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x020000CA RID: 202
	public sealed class SeededRunIndicatorView_ResponseDataFormatter : IMessagePackFormatter<SeededRunIndicatorView.ResponseData>, IMessagePackFormatter
	{
		// Token: 0x06000255 RID: 597 RVA: 0x00012DED File Offset: 0x00010FED
		public void Serialize(ref MessagePackWriter writer, SeededRunIndicatorView.ResponseData value, MessagePackSerializerOptions options)
		{
			IFormatterResolver resolver = options.Resolver;
			writer.WriteArrayHeader(1);
			resolver.GetFormatterWithVerify<string>().Serialize(ref writer, value.RequestSeed, options);
		}

		// Token: 0x06000256 RID: 598 RVA: 0x00012E10 File Offset: 0x00011010
		public SeededRunIndicatorView.ResponseData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			IFormatterResolver resolver = options.Resolver;
			int num = reader.ReadArrayHeader();
			SeededRunIndicatorView.ResponseData responseData = default(SeededRunIndicatorView.ResponseData);
			for (int i = 0; i < num; i++)
			{
				if (i == 0)
				{
					responseData.RequestSeed = resolver.GetFormatterWithVerify<string>().Deserialize(ref reader, options);
				}
				else
				{
					reader.Skip();
				}
			}
			int depth = reader.Depth;
			reader.Depth = depth - 1;
			return responseData;
		}
	}
}
