using System;
using Kitchen.ShopBuilder;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x02000019 RID: 25
	public sealed class BlueprintView_ViewDataFormatter : IMessagePackFormatter<BlueprintView.ViewData>, IMessagePackFormatter
	{
		// Token: 0x06000042 RID: 66 RVA: 0x00005388 File Offset: 0x00003588
		public void Serialize(ref MessagePackWriter writer, BlueprintView.ViewData value, MessagePackSerializerOptions options)
		{
			IFormatterResolver resolver = options.Resolver;
			writer.WriteArrayHeader(6);
			writer.Write(value.IconPrefab);
			writer.Write(value.PlayerMoney);
			writer.Write(value.Price);
			writer.Write(value.IsCopy);
			resolver.GetFormatterWithVerify<ShopStapleType>().Serialize(ref writer, value.Staple, options);
			writer.Write(value.AnyEnchantingDesk);
		}

		// Token: 0x06000043 RID: 67 RVA: 0x000053F0 File Offset: 0x000035F0
		public BlueprintView.ViewData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			IFormatterResolver resolver = options.Resolver;
			int num = reader.ReadArrayHeader();
			BlueprintView.ViewData viewData = default(BlueprintView.ViewData);
			for (int i = 0; i < num; i++)
			{
				switch (i)
				{
				case 0:
					viewData.IconPrefab = reader.ReadInt32();
					break;
				case 1:
					viewData.PlayerMoney = reader.ReadInt32();
					break;
				case 2:
					viewData.Price = reader.ReadInt32();
					break;
				case 3:
					viewData.IsCopy = reader.ReadBoolean();
					break;
				case 4:
					viewData.Staple = resolver.GetFormatterWithVerify<ShopStapleType>().Deserialize(ref reader, options);
					break;
				case 5:
					viewData.AnyEnchantingDesk = reader.ReadBoolean();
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
