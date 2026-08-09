using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x0200000C RID: 12
	public sealed class ApplianceDrinkView_ViewDataFormatter : IMessagePackFormatter<ApplianceDrinkView.ViewData>, IMessagePackFormatter
	{
		// Token: 0x0600001B RID: 27 RVA: 0x00004741 File Offset: 0x00002941
		public void Serialize(ref MessagePackWriter writer, ApplianceDrinkView.ViewData value, MessagePackSerializerOptions options)
		{
			IFormatterResolver resolver = options.Resolver;
			writer.WriteArrayHeader(1);
			resolver.GetFormatterWithVerify<DrinkData>().Serialize(ref writer, value.Drink, options);
		}

		// Token: 0x0600001C RID: 28 RVA: 0x00004764 File Offset: 0x00002964
		public ApplianceDrinkView.ViewData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			IFormatterResolver resolver = options.Resolver;
			int num = reader.ReadArrayHeader();
			ApplianceDrinkView.ViewData viewData = default(ApplianceDrinkView.ViewData);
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
