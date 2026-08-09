using System;
using KitchenData;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x02000080 RID: 128
	public sealed class ItemView_ViewDataFormatter : IMessagePackFormatter<ItemView.ViewData>, IMessagePackFormatter
	{
		// Token: 0x06000177 RID: 375 RVA: 0x0000F150 File Offset: 0x0000D350
		public void Serialize(ref MessagePackWriter writer, ItemView.ViewData value, MessagePackSerializerOptions options)
		{
			IFormatterResolver resolver = options.Resolver;
			writer.WriteArrayHeader(5);
			writer.Write(value.ItemID);
			resolver.GetFormatterWithVerify<ItemList>().Serialize(ref writer, value.Components, options);
			writer.Write(value.IsDemoLocked);
			writer.Write(value.UndergoingProcess);
			writer.Write(value.IsPartial);
		}

		// Token: 0x06000178 RID: 376 RVA: 0x0000F1AC File Offset: 0x0000D3AC
		public ItemView.ViewData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			IFormatterResolver resolver = options.Resolver;
			int num = reader.ReadArrayHeader();
			ItemView.ViewData viewData = default(ItemView.ViewData);
			for (int i = 0; i < num; i++)
			{
				switch (i)
				{
				case 0:
					viewData.ItemID = reader.ReadInt32();
					break;
				case 1:
					viewData.Components = resolver.GetFormatterWithVerify<ItemList>().Deserialize(ref reader, options);
					break;
				case 2:
					viewData.IsDemoLocked = reader.ReadBoolean();
					break;
				case 3:
					viewData.UndergoingProcess = reader.ReadBoolean();
					break;
				case 4:
					viewData.IsPartial = reader.ReadBoolean();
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
