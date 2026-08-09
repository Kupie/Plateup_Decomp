using System;
using System.Collections.Generic;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x02000073 RID: 115
	public sealed class InfoManagerResponseDataFormatter : IMessagePackFormatter<InfoManagerResponseData>, IMessagePackFormatter
	{
		// Token: 0x06000150 RID: 336 RVA: 0x0000E60E File Offset: 0x0000C80E
		public void Serialize(ref MessagePackWriter writer, InfoManagerResponseData value, MessagePackSerializerOptions options)
		{
			IFormatterResolver resolver = options.Resolver;
			writer.WriteArrayHeader(1);
			resolver.GetFormatterWithVerify<List<InfoManagerResponseUpdate>>().Serialize(ref writer, value.Updates, options);
		}

		// Token: 0x06000151 RID: 337 RVA: 0x0000E630 File Offset: 0x0000C830
		public InfoManagerResponseData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			IFormatterResolver resolver = options.Resolver;
			int num = reader.ReadArrayHeader();
			InfoManagerResponseData infoManagerResponseData = default(InfoManagerResponseData);
			for (int i = 0; i < num; i++)
			{
				if (i == 0)
				{
					infoManagerResponseData.Updates = resolver.GetFormatterWithVerify<List<InfoManagerResponseUpdate>>().Deserialize(ref reader, options);
				}
				else
				{
					reader.Skip();
				}
			}
			int depth = reader.Depth;
			reader.Depth = depth - 1;
			return infoManagerResponseData;
		}
	}
}
