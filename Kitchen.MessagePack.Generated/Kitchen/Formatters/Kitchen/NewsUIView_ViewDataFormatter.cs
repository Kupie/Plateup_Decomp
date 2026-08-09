using System;
using System.Collections.Generic;
using KitchenData;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x02000094 RID: 148
	public sealed class NewsUIView_ViewDataFormatter : IMessagePackFormatter<NewsUIView.ViewData>, IMessagePackFormatter
	{
		// Token: 0x060001B3 RID: 435 RVA: 0x000101C8 File Offset: 0x0000E3C8
		public void Serialize(ref MessagePackWriter writer, NewsUIView.ViewData value, MessagePackSerializerOptions options)
		{
			IFormatterResolver resolver = options.Resolver;
			writer.WriteArrayHeader(4);
			resolver.GetFormatterWithVerify<List<PlayerInputData>>().Serialize(ref writer, value.Inputs, options);
			writer.Write(value.RewardID);
			resolver.GetFormatterWithVerify<NewsItemType>().Serialize(ref writer, value.Type, options);
			resolver.GetFormatterWithVerify<PlantStrength>().Serialize(ref writer, value.PlantStrength, options);
		}

		// Token: 0x060001B4 RID: 436 RVA: 0x00010228 File Offset: 0x0000E428
		public NewsUIView.ViewData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			IFormatterResolver resolver = options.Resolver;
			int num = reader.ReadArrayHeader();
			NewsUIView.ViewData viewData = default(NewsUIView.ViewData);
			for (int i = 0; i < num; i++)
			{
				switch (i)
				{
				case 0:
					viewData.Inputs = resolver.GetFormatterWithVerify<List<PlayerInputData>>().Deserialize(ref reader, options);
					break;
				case 1:
					viewData.RewardID = reader.ReadInt32();
					break;
				case 2:
					viewData.Type = resolver.GetFormatterWithVerify<NewsItemType>().Deserialize(ref reader, options);
					break;
				case 3:
					viewData.PlantStrength = resolver.GetFormatterWithVerify<PlantStrength>().Deserialize(ref reader, options);
					break;
				default:
					reader.Skip();
					break;
				}
			}
			int depth = reader.Depth;
			reader.Depth = depth - 1;
			return viewData;
		}
	}
}
