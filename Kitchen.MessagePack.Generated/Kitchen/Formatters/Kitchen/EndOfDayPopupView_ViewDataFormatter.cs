using System;
using System.Collections.Generic;
using KitchenData;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x0200004C RID: 76
	public sealed class EndOfDayPopupView_ViewDataFormatter : IMessagePackFormatter<EndOfDayPopupView.ViewData>, IMessagePackFormatter
	{
		// Token: 0x060000DB RID: 219 RVA: 0x00007E00 File Offset: 0x00006000
		public void Serialize(ref MessagePackWriter writer, EndOfDayPopupView.ViewData value, MessagePackSerializerOptions options)
		{
			IFormatterResolver resolver = options.Resolver;
			writer.WriteArrayHeader(4);
			resolver.GetFormatterWithVerify<List<PlayerInputData>>().Serialize(ref writer, value.Inputs, options);
			resolver.GetFormatterWithVerify<CPopupEndDayData>().Serialize(ref writer, value.PopupData, options);
			resolver.GetFormatterWithVerify<DataObjectList>().Serialize(ref writer, value.Identifiers, options);
			resolver.GetFormatterWithVerify<DataObjectList>().Serialize(ref writer, value.Amounts, options);
		}

		// Token: 0x060000DC RID: 220 RVA: 0x00007E68 File Offset: 0x00006068
		public EndOfDayPopupView.ViewData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			IFormatterResolver resolver = options.Resolver;
			int num = reader.ReadArrayHeader();
			EndOfDayPopupView.ViewData viewData = default(EndOfDayPopupView.ViewData);
			for (int i = 0; i < num; i++)
			{
				switch (i)
				{
				case 0:
					viewData.Inputs = resolver.GetFormatterWithVerify<List<PlayerInputData>>().Deserialize(ref reader, options);
					break;
				case 1:
					viewData.PopupData = resolver.GetFormatterWithVerify<CPopupEndDayData>().Deserialize(ref reader, options);
					break;
				case 2:
					viewData.Identifiers = resolver.GetFormatterWithVerify<DataObjectList>().Deserialize(ref reader, options);
					break;
				case 3:
					viewData.Amounts = resolver.GetFormatterWithVerify<DataObjectList>().Deserialize(ref reader, options);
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
