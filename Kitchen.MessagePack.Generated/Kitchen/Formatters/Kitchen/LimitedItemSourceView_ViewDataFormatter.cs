using System;
using KitchenData;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x02000088 RID: 136
	public sealed class LimitedItemSourceView_ViewDataFormatter : IMessagePackFormatter<LimitedItemSourceView.ViewData>, IMessagePackFormatter
	{
		// Token: 0x0600018F RID: 399 RVA: 0x0000F7D1 File Offset: 0x0000D9D1
		public void Serialize(ref MessagePackWriter writer, LimitedItemSourceView.ViewData value, MessagePackSerializerOptions options)
		{
			IFormatterResolver resolver = options.Resolver;
			writer.WriteArrayHeader(3);
			writer.Write(value.DisplayedType);
			resolver.GetFormatterWithVerify<ItemList>().Serialize(ref writer, value.DisplayedComponents, options);
			writer.Write(value.Amount);
		}

		// Token: 0x06000190 RID: 400 RVA: 0x0000F80C File Offset: 0x0000DA0C
		public LimitedItemSourceView.ViewData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			IFormatterResolver resolver = options.Resolver;
			int num = reader.ReadArrayHeader();
			LimitedItemSourceView.ViewData viewData = default(LimitedItemSourceView.ViewData);
			for (int i = 0; i < num; i++)
			{
				switch (i)
				{
				case 0:
					viewData.DisplayedType = reader.ReadInt32();
					break;
				case 1:
					viewData.DisplayedComponents = resolver.GetFormatterWithVerify<ItemList>().Deserialize(ref reader, options);
					break;
				case 2:
					viewData.Amount = reader.ReadInt32();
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
