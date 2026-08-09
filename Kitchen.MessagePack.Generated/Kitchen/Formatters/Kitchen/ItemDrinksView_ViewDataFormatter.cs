using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x0200007A RID: 122
	public sealed class ItemDrinksView_ViewDataFormatter : IMessagePackFormatter<ItemDrinksView.ViewData>, IMessagePackFormatter
	{
		// Token: 0x06000165 RID: 357 RVA: 0x0000EBB9 File Offset: 0x0000CDB9
		public void Serialize(ref MessagePackWriter writer, ItemDrinksView.ViewData value, MessagePackSerializerOptions options)
		{
			IFormatterResolver resolver = options.Resolver;
			writer.WriteArrayHeader(1);
			resolver.GetFormatterWithVerify<DrinkData>().Serialize(ref writer, value.Drink, options);
		}

		// Token: 0x06000166 RID: 358 RVA: 0x0000EBDC File Offset: 0x0000CDDC
		public ItemDrinksView.ViewData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			IFormatterResolver resolver = options.Resolver;
			int num = reader.ReadArrayHeader();
			ItemDrinksView.ViewData viewData = default(ItemDrinksView.ViewData);
			for (int i = 0; i < num; i++)
			{
				if (i == 0)
				{
					viewData.Drink = resolver.GetFormatterWithVerify<DrinkData>().Deserialize(ref reader, options);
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
