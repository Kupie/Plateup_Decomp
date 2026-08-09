using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x02000090 RID: 144
	public sealed class NameplateView_ResponseDataFormatter : IMessagePackFormatter<NameplateView.ResponseData>, IMessagePackFormatter
	{
		// Token: 0x060001A7 RID: 423 RVA: 0x0000FDBD File Offset: 0x0000DFBD
		public void Serialize(ref MessagePackWriter writer, NameplateView.ResponseData value, MessagePackSerializerOptions options)
		{
			IFormatterResolver resolver = options.Resolver;
			writer.WriteArrayHeader(1);
			resolver.GetFormatterWithVerify<string>().Serialize(ref writer, value.NewName, options);
		}

		// Token: 0x060001A8 RID: 424 RVA: 0x0000FDE0 File Offset: 0x0000DFE0
		public NameplateView.ResponseData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			IFormatterResolver resolver = options.Resolver;
			int num = reader.ReadArrayHeader();
			NameplateView.ResponseData responseData = default(NameplateView.ResponseData);
			for (int i = 0; i < num; i++)
			{
				if (i == 0)
				{
					responseData.NewName = resolver.GetFormatterWithVerify<string>().Deserialize(ref reader, options);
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
