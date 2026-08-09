using System;
using System.Collections.Generic;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x02000079 RID: 121
	public sealed class ItemCollectionView_ViewDataFormatter : IMessagePackFormatter<ItemCollectionView.ViewData>, IMessagePackFormatter
	{
		// Token: 0x06000162 RID: 354 RVA: 0x0000EAEF File Offset: 0x0000CCEF
		public void Serialize(ref MessagePackWriter writer, ItemCollectionView.ViewData value, MessagePackSerializerOptions options)
		{
			IFormatterResolver resolver = options.Resolver;
			writer.WriteArrayHeader(2);
			resolver.GetFormatterWithVerify<List<ItemCollectionView.ItemData>>().Serialize(ref writer, value.Items, options);
			writer.Write(value.IsHidden);
		}

		// Token: 0x06000163 RID: 355 RVA: 0x0000EB1C File Offset: 0x0000CD1C
		public ItemCollectionView.ViewData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			IFormatterResolver resolver = options.Resolver;
			int num = reader.ReadArrayHeader();
			ItemCollectionView.ViewData viewData = default(ItemCollectionView.ViewData);
			for (int i = 0; i < num; i++)
			{
				if (i != 0)
				{
					if (i != 1)
					{
						reader.Skip();
					}
					else
					{
						viewData.IsHidden = reader.ReadBoolean();
					}
				}
				else
				{
					viewData.Items = resolver.GetFormatterWithVerify<List<ItemCollectionView.ItemData>>().Deserialize(ref reader, options);
				}
			}
			int depth = reader.Depth;
			reader.Depth = depth - 1;
			return viewData;
		}
	}
}
