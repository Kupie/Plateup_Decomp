using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x0200007B RID: 123
	public sealed class ItemHolderView_ItemHolderDataFormatter : IMessagePackFormatter<ItemHolderView.ItemHolderData>, IMessagePackFormatter
	{
		// Token: 0x06000168 RID: 360 RVA: 0x0000EC64 File Offset: 0x0000CE64
		public void Serialize(ref MessagePackWriter writer, ItemHolderView.ItemHolderData value, MessagePackSerializerOptions options)
		{
			IFormatterResolver resolver = options.Resolver;
			writer.WriteArrayHeader(4);
			resolver.GetFormatterWithVerify<ViewIdentifier>().Serialize(ref writer, value.Item, options);
			writer.Write(value.StorageIndex);
			writer.Write(value.IsStorage);
			writer.Write(value.IsTool);
		}

		// Token: 0x06000169 RID: 361 RVA: 0x0000ECB4 File Offset: 0x0000CEB4
		public ItemHolderView.ItemHolderData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			IFormatterResolver resolver = options.Resolver;
			int num = reader.ReadArrayHeader();
			ItemHolderView.ItemHolderData itemHolderData = default(ItemHolderView.ItemHolderData);
			for (int i = 0; i < num; i++)
			{
				switch (i)
				{
				case 0:
					itemHolderData.Item = resolver.GetFormatterWithVerify<ViewIdentifier>().Deserialize(ref reader, options);
					break;
				case 1:
					itemHolderData.StorageIndex = reader.ReadInt32();
					break;
				case 2:
					itemHolderData.IsStorage = reader.ReadBoolean();
					break;
				case 3:
					itemHolderData.IsTool = reader.ReadBoolean();
					break;
				default:
					reader.Skip();
					break;
				}
			}
			int depth = reader.Depth;
			reader.Depth = depth - 1;
			return itemHolderData;
		}
	}
}
