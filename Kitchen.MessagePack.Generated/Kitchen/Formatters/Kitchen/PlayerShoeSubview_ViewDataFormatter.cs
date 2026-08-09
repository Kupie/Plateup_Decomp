using System;
using KitchenData;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x020000B3 RID: 179
	public sealed class PlayerShoeSubview_ViewDataFormatter : IMessagePackFormatter<PlayerShoeSubview.ViewData>, IMessagePackFormatter
	{
		// Token: 0x06000210 RID: 528 RVA: 0x00011D9A File Offset: 0x0000FF9A
		public void Serialize(ref MessagePackWriter writer, PlayerShoeSubview.ViewData value, MessagePackSerializerOptions options)
		{
			IFormatterResolver resolver = options.Resolver;
			writer.WriteArrayHeader(1);
			resolver.GetFormatterWithVerify<PlayerShoe>().Serialize(ref writer, value.Shoe, options);
		}

		// Token: 0x06000211 RID: 529 RVA: 0x00011DBC File Offset: 0x0000FFBC
		public PlayerShoeSubview.ViewData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			IFormatterResolver resolver = options.Resolver;
			int num = reader.ReadArrayHeader();
			PlayerShoeSubview.ViewData viewData = default(PlayerShoeSubview.ViewData);
			for (int i = 0; i < num; i++)
			{
				if (i == 0)
				{
					viewData.Shoe = resolver.GetFormatterWithVerify<PlayerShoe>().Deserialize(ref reader, options);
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
