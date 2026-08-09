using System;
using System.Collections.Generic;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x02000030 RID: 48
	public sealed class CardsSubview_ViewDataFormatter : IMessagePackFormatter<CardsSubview.ViewData>, IMessagePackFormatter
	{
		// Token: 0x06000087 RID: 135 RVA: 0x0000657E File Offset: 0x0000477E
		public void Serialize(ref MessagePackWriter writer, CardsSubview.ViewData value, MessagePackSerializerOptions options)
		{
			IFormatterResolver resolver = options.Resolver;
			writer.WriteArrayHeader(1);
			resolver.GetFormatterWithVerify<List<int>>().Serialize(ref writer, value.Unlocks, options);
		}

		// Token: 0x06000088 RID: 136 RVA: 0x000065A0 File Offset: 0x000047A0
		public CardsSubview.ViewData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			IFormatterResolver resolver = options.Resolver;
			int num = reader.ReadArrayHeader();
			CardsSubview.ViewData viewData = default(CardsSubview.ViewData);
			for (int i = 0; i < num; i++)
			{
				if (i == 0)
				{
					viewData.Unlocks = resolver.GetFormatterWithVerify<List<int>>().Deserialize(ref reader, options);
				}
				else
				{
					reader.Skip();
				}
			}
			int depth = reader.Depth;
			reader.Depth = depth - 1;
			return viewData;
		}
	}
}
