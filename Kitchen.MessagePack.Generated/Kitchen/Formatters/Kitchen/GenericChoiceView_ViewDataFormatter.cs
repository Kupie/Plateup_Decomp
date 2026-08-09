using System;
using System.Collections.Generic;
using KitchenData;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x0200005E RID: 94
	public sealed class GenericChoiceView_ViewDataFormatter : IMessagePackFormatter<GenericChoiceView.ViewData>, IMessagePackFormatter
	{
		// Token: 0x06000111 RID: 273 RVA: 0x000089FC File Offset: 0x00006BFC
		public void Serialize(ref MessagePackWriter writer, GenericChoiceView.ViewData value, MessagePackSerializerOptions options)
		{
			IFormatterResolver resolver = options.Resolver;
			writer.WriteArrayHeader(5);
			resolver.GetFormatterWithVerify<List<PlayerInputData>>().Serialize(ref writer, value.Inputs, options);
			resolver.GetFormatterWithVerify<GenericChoiceType>().Serialize(ref writer, value.Type, options);
			resolver.GetFormatterWithVerify<PopupType>().Serialize(ref writer, value.TextSet, options);
			writer.Write(value.IsPaused);
			resolver.GetFormatterWithVerify<IManagedPopupData>().Serialize(ref writer, value.PopupData, options);
		}

		// Token: 0x06000112 RID: 274 RVA: 0x00008A70 File Offset: 0x00006C70
		public GenericChoiceView.ViewData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			IFormatterResolver resolver = options.Resolver;
			int num = reader.ReadArrayHeader();
			GenericChoiceView.ViewData viewData = default(GenericChoiceView.ViewData);
			for (int i = 0; i < num; i++)
			{
				switch (i)
				{
				case 0:
					viewData.Inputs = resolver.GetFormatterWithVerify<List<PlayerInputData>>().Deserialize(ref reader, options);
					break;
				case 1:
					viewData.Type = resolver.GetFormatterWithVerify<GenericChoiceType>().Deserialize(ref reader, options);
					break;
				case 2:
					viewData.TextSet = resolver.GetFormatterWithVerify<PopupType>().Deserialize(ref reader, options);
					break;
				case 3:
					viewData.IsPaused = reader.ReadBoolean();
					break;
				case 4:
					viewData.PopupData = resolver.GetFormatterWithVerify<IManagedPopupData>().Deserialize(ref reader, options);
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
