using System;
using KitchenData;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x0200000E RID: 14
	public sealed class ApplianceInfoView_ViewDataFormatter : IMessagePackFormatter<ApplianceInfoView.ViewData>, IMessagePackFormatter
	{
		// Token: 0x06000021 RID: 33 RVA: 0x000048C4 File Offset: 0x00002AC4
		public void Serialize(ref MessagePackWriter writer, ApplianceInfoView.ViewData value, MessagePackSerializerOptions options)
		{
			IFormatterResolver resolver = options.Resolver;
			writer.WriteArrayHeader(7);
			writer.Write(value.ID);
			writer.Write(value.PlayerMoney);
			resolver.GetFormatterWithVerify<CApplianceInfo.ApplianceInfoMode>().Serialize(ref writer, value.Mode, options);
			writer.Write(value.Price);
			writer.Write(value.AnyEnchantingDesk);
			resolver.GetFormatterWithVerify<DataObjectList>().Serialize(ref writer, value.Modifiers, options);
			resolver.GetFormatterWithVerify<PlantStrength>().Serialize(ref writer, value.PlantStrength, options);
		}

		// Token: 0x06000022 RID: 34 RVA: 0x00004948 File Offset: 0x00002B48
		public ApplianceInfoView.ViewData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			IFormatterResolver resolver = options.Resolver;
			int num = reader.ReadArrayHeader();
			ApplianceInfoView.ViewData viewData = default(ApplianceInfoView.ViewData);
			for (int i = 0; i < num; i++)
			{
				switch (i)
				{
				case 0:
					viewData.ID = reader.ReadInt32();
					break;
				case 1:
					viewData.PlayerMoney = reader.ReadInt32();
					break;
				case 2:
					viewData.Mode = resolver.GetFormatterWithVerify<CApplianceInfo.ApplianceInfoMode>().Deserialize(ref reader, options);
					break;
				case 3:
					viewData.Price = reader.ReadInt32();
					break;
				case 4:
					viewData.AnyEnchantingDesk = reader.ReadBoolean();
					break;
				case 5:
					viewData.Modifiers = resolver.GetFormatterWithVerify<DataObjectList>().Deserialize(ref reader, options);
					break;
				case 6:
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
