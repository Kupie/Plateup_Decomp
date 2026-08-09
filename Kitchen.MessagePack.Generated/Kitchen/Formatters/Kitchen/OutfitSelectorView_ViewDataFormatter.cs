using System;
using KitchenData;
using MessagePack;
using MessagePack.Formatters;
using UnityEngine;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x02000098 RID: 152
	public sealed class OutfitSelectorView_ViewDataFormatter : IMessagePackFormatter<OutfitSelectorView.ViewData>, IMessagePackFormatter
	{
		// Token: 0x060001BF RID: 447 RVA: 0x00010476 File Offset: 0x0000E676
		public void Serialize(ref MessagePackWriter writer, OutfitSelectorView.ViewData value, MessagePackSerializerOptions options)
		{
			IFormatterResolver resolver = options.Resolver;
			writer.WriteArrayHeader(2);
			resolver.GetFormatterWithVerify<DataObjectList>().Serialize(ref writer, value.Outfit, options);
			resolver.GetFormatterWithVerify<Color>().Serialize(ref writer, value.PlayerColour, options);
		}

		// Token: 0x060001C0 RID: 448 RVA: 0x000104AC File Offset: 0x0000E6AC
		public OutfitSelectorView.ViewData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			IFormatterResolver resolver = options.Resolver;
			int num = reader.ReadArrayHeader();
			OutfitSelectorView.ViewData viewData = default(OutfitSelectorView.ViewData);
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
						viewData.PlayerColour = resolver.GetFormatterWithVerify<Color>().Deserialize(ref reader, options);
					}
				}
				else
				{
					viewData.Outfit = resolver.GetFormatterWithVerify<DataObjectList>().Deserialize(ref reader, options);
				}
			}
			int depth = reader.Depth;
			reader.Depth = depth - 1;
			return viewData;
		}
	}
}
