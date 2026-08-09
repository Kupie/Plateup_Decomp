using System;
using KitchenData;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x020000AC RID: 172
	public sealed class PlayerCosmeticSubview_ViewDataFormatter : IMessagePackFormatter<PlayerCosmeticSubview.ViewData>, IMessagePackFormatter
	{
		// Token: 0x060001FB RID: 507 RVA: 0x000116C8 File Offset: 0x0000F8C8
		public void Serialize(ref MessagePackWriter writer, PlayerCosmeticSubview.ViewData value, MessagePackSerializerOptions options)
		{
			IFormatterResolver resolver = options.Resolver;
			writer.WriteArrayHeader(1);
			resolver.GetFormatterWithVerify<DataObjectList>().Serialize(ref writer, value.Cosmetics, options);
		}

		// Token: 0x060001FC RID: 508 RVA: 0x000116EC File Offset: 0x0000F8EC
		public PlayerCosmeticSubview.ViewData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			IFormatterResolver resolver = options.Resolver;
			int num = reader.ReadArrayHeader();
			PlayerCosmeticSubview.ViewData viewData = default(PlayerCosmeticSubview.ViewData);
			for (int i = 0; i < num; i++)
			{
				if (i == 0)
				{
					viewData.Cosmetics = resolver.GetFormatterWithVerify<DataObjectList>().Deserialize(ref reader, options);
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
