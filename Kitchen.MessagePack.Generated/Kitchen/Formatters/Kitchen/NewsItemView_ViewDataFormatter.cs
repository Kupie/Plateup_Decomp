using System;
using KitchenData;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x02000092 RID: 146
	public sealed class NewsItemView_ViewDataFormatter : IMessagePackFormatter<NewsItemView.ViewData>, IMessagePackFormatter
	{
		// Token: 0x060001AD RID: 429 RVA: 0x0000FF68 File Offset: 0x0000E168
		public void Serialize(ref MessagePackWriter writer, NewsItemView.ViewData value, MessagePackSerializerOptions options)
		{
			IFormatterResolver resolver = options.Resolver;
			writer.WriteArrayHeader(7);
			writer.Write(value.RewardID);
			resolver.GetFormatterWithVerify<NewsItemType>().Serialize(ref writer, value.Type, options);
			writer.Write(value.Active);
			resolver.GetFormatterWithVerify<CExpChange>().Serialize(ref writer, value.ExpChange, options);
			resolver.GetFormatterWithVerify<LossReason>().Serialize(ref writer, value.Reason, options);
			resolver.GetFormatterWithVerify<PlantStrength>().Serialize(ref writer, value.Strength, options);
			writer.Write(value.Modifier);
		}

		// Token: 0x060001AE RID: 430 RVA: 0x0000FFF4 File Offset: 0x0000E1F4
		public NewsItemView.ViewData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			IFormatterResolver resolver = options.Resolver;
			int num = reader.ReadArrayHeader();
			NewsItemView.ViewData viewData = default(NewsItemView.ViewData);
			for (int i = 0; i < num; i++)
			{
				switch (i)
				{
				case 0:
					viewData.RewardID = reader.ReadInt32();
					break;
				case 1:
					viewData.Type = resolver.GetFormatterWithVerify<NewsItemType>().Deserialize(ref reader, options);
					break;
				case 2:
					viewData.Active = reader.ReadBoolean();
					break;
				case 3:
					viewData.ExpChange = resolver.GetFormatterWithVerify<CExpChange>().Deserialize(ref reader, options);
					break;
				case 4:
					viewData.Reason = resolver.GetFormatterWithVerify<LossReason>().Deserialize(ref reader, options);
					break;
				case 5:
					viewData.Strength = resolver.GetFormatterWithVerify<PlantStrength>().Deserialize(ref reader, options);
					break;
				case 6:
					viewData.Modifier = reader.ReadInt32();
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
