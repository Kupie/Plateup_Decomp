using System;
using KitchenData;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x02000038 RID: 56
	public sealed class ConveyItemsView_ViewDataFormatter : IMessagePackFormatter<ConveyItemsView.ViewData>, IMessagePackFormatter
	{
		// Token: 0x0600009F RID: 159 RVA: 0x00006A48 File Offset: 0x00004C48
		public void Serialize(ref MessagePackWriter writer, ConveyItemsView.ViewData value, MessagePackSerializerOptions options)
		{
			IFormatterResolver resolver = options.Resolver;
			writer.WriteArrayHeader(6);
			writer.Write(value.PushAmount);
			resolver.GetFormatterWithVerify<CConveyPushItems.ConveyState>().Serialize(ref writer, value.State, options);
			writer.Write(value.SmartActive);
			writer.Write(value.SmartFilter);
			resolver.GetFormatterWithVerify<ItemList>().Serialize(ref writer, value.SmartFilterComponents, options);
			resolver.GetFormatterWithVerify<Orientation>().Serialize(ref writer, value.PushDirection, options);
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x00006AC0 File Offset: 0x00004CC0
		public ConveyItemsView.ViewData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			IFormatterResolver resolver = options.Resolver;
			int num = reader.ReadArrayHeader();
			ConveyItemsView.ViewData viewData = default(ConveyItemsView.ViewData);
			for (int i = 0; i < num; i++)
			{
				switch (i)
				{
				case 0:
					viewData.PushAmount = reader.ReadSingle();
					break;
				case 1:
					viewData.State = resolver.GetFormatterWithVerify<CConveyPushItems.ConveyState>().Deserialize(ref reader, options);
					break;
				case 2:
					viewData.SmartActive = reader.ReadBoolean();
					break;
				case 3:
					viewData.SmartFilter = reader.ReadInt32();
					break;
				case 4:
					viewData.SmartFilterComponents = resolver.GetFormatterWithVerify<ItemList>().Deserialize(ref reader, options);
					break;
				case 5:
					viewData.PushDirection = resolver.GetFormatterWithVerify<Orientation>().Deserialize(ref reader, options);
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
