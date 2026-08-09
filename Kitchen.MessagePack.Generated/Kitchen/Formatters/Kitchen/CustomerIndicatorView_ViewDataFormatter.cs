using System;
using KitchenData;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x0200003F RID: 63
	public sealed class CustomerIndicatorView_ViewDataFormatter : IMessagePackFormatter<CustomerIndicatorView.ViewData>, IMessagePackFormatter
	{
		// Token: 0x060000B4 RID: 180 RVA: 0x00006FE0 File Offset: 0x000051E0
		public void Serialize(ref MessagePackWriter writer, CustomerIndicatorView.ViewData value, MessagePackSerializerOptions options)
		{
			IFormatterResolver resolver = options.Resolver;
			writer.WriteArrayHeader(9);
			writer.Write(value.HasPatience);
			writer.Write(value.Patience);
			resolver.GetFormatterWithVerify<PatienceReason>().Serialize(ref writer, value.PatienceReason, options);
			resolver.GetFormatterWithVerify<DrinkData>().Serialize(ref writer, value.Drink, options);
			writer.Write(value.WantsDrink);
			writer.Write(value.IsHidden);
			resolver.GetFormatterWithVerify<DisplayedPatienceFactor>().Serialize(ref writer, value.PatienceFactors, options);
			writer.Write(value.IsObfuscated);
			writer.Write(value.IsActivelyDecreasing);
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x0000707C File Offset: 0x0000527C
		public CustomerIndicatorView.ViewData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			IFormatterResolver resolver = options.Resolver;
			int num = reader.ReadArrayHeader();
			CustomerIndicatorView.ViewData viewData = default(CustomerIndicatorView.ViewData);
			for (int i = 0; i < num; i++)
			{
				switch (i)
				{
				case 0:
					viewData.HasPatience = reader.ReadBoolean();
					break;
				case 1:
					viewData.Patience = reader.ReadSingle();
					break;
				case 2:
					viewData.PatienceReason = resolver.GetFormatterWithVerify<PatienceReason>().Deserialize(ref reader, options);
					break;
				case 3:
					viewData.Drink = resolver.GetFormatterWithVerify<DrinkData>().Deserialize(ref reader, options);
					break;
				case 4:
					viewData.WantsDrink = reader.ReadBoolean();
					break;
				case 5:
					viewData.IsHidden = reader.ReadBoolean();
					break;
				case 6:
					viewData.PatienceFactors = resolver.GetFormatterWithVerify<DisplayedPatienceFactor>().Deserialize(ref reader, options);
					break;
				case 7:
					viewData.IsObfuscated = reader.ReadBoolean();
					break;
				case 8:
					viewData.IsActivelyDecreasing = reader.ReadBoolean();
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
