using System;
using KitchenData;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x0200007E RID: 126
	public sealed class ItemVariableStorageView_ItemDataFormatter : IMessagePackFormatter<ItemVariableStorageView.ItemData>, IMessagePackFormatter
	{
		// Token: 0x06000171 RID: 369 RVA: 0x0000EEBC File Offset: 0x0000D0BC
		public void Serialize(ref MessagePackWriter writer, ItemVariableStorageView.ItemData value, MessagePackSerializerOptions options)
		{
			IFormatterResolver resolver = options.Resolver;
			writer.WriteArrayHeader(4);
			writer.Write(value.Item);
			resolver.GetFormatterWithVerify<ItemList>().Serialize(ref writer, value.ItemList, options);
			writer.Write(value.SplitCount);
			writer.Write(value.SplitMax);
		}

		// Token: 0x06000172 RID: 370 RVA: 0x0000EF0C File Offset: 0x0000D10C
		public ItemVariableStorageView.ItemData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			IFormatterResolver resolver = options.Resolver;
			int num = reader.ReadArrayHeader();
			ItemVariableStorageView.ItemData itemData = default(ItemVariableStorageView.ItemData);
			for (int i = 0; i < num; i++)
			{
				switch (i)
				{
				case 0:
					itemData.Item = reader.ReadInt32();
					break;
				case 1:
					itemData.ItemList = resolver.GetFormatterWithVerify<ItemList>().Deserialize(ref reader, options);
					break;
				case 2:
					itemData.SplitCount = reader.ReadInt32();
					break;
				case 3:
					itemData.SplitMax = reader.ReadInt32();
					break;
				default:
					reader.Skip();
					break;
				}
			}
			int depth = reader.Depth;
			reader.Depth = depth - 1;
			return itemData;
		}
	}
}
