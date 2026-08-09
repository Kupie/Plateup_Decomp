using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x0200007D RID: 125
	public sealed class ItemStorageView_ViewDataFormatter : IMessagePackFormatter<ItemStorageView.ViewData>, IMessagePackFormatter
	{
		// Token: 0x0600016E RID: 366 RVA: 0x0000EE2D File Offset: 0x0000D02D
		public void Serialize(ref MessagePackWriter writer, ItemStorageView.ViewData value, MessagePackSerializerOptions options)
		{
			writer.WriteArrayHeader(1);
			writer.Write(value.Count);
		}

		// Token: 0x0600016F RID: 367 RVA: 0x0000EE44 File Offset: 0x0000D044
		public ItemStorageView.ViewData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			int num = reader.ReadArrayHeader();
			ItemStorageView.ViewData viewData = default(ItemStorageView.ViewData);
			for (int i = 0; i < num; i++)
			{
				if (i == 0)
				{
					viewData.Count = reader.ReadInt32();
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
