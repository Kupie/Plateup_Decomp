using System;
using KitchenData;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x02000057 RID: 87
	public sealed class FranchiseCardSetBubbleView_ViewDataFormatter : IMessagePackFormatter<FranchiseCardSetBubbleView.ViewData>, IMessagePackFormatter
	{
		// Token: 0x060000FC RID: 252 RVA: 0x00008534 File Offset: 0x00006734
		public void Serialize(ref MessagePackWriter writer, FranchiseCardSetBubbleView.ViewData value, MessagePackSerializerOptions options)
		{
			IFormatterResolver resolver = options.Resolver;
			writer.WriteArrayHeader(1);
			resolver.GetFormatterWithVerify<DataObjectList>().Serialize(ref writer, value.Cards, options);
		}

		// Token: 0x060000FD RID: 253 RVA: 0x00008558 File Offset: 0x00006758
		public FranchiseCardSetBubbleView.ViewData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			IFormatterResolver resolver = options.Resolver;
			int num = reader.ReadArrayHeader();
			FranchiseCardSetBubbleView.ViewData viewData = default(FranchiseCardSetBubbleView.ViewData);
			for (int i = 0; i < num; i++)
			{
				if (i == 0)
				{
					viewData.Cards = resolver.GetFormatterWithVerify<DataObjectList>().Deserialize(ref reader, options);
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
