using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x0200007C RID: 124
	public sealed class ItemSourceView_ViewDataFormatter : IMessagePackFormatter<ItemSourceView.ViewData>, IMessagePackFormatter
	{
		// Token: 0x0600016B RID: 363 RVA: 0x0000ED7E File Offset: 0x0000CF7E
		public void Serialize(ref MessagePackWriter writer, ItemSourceView.ViewData value, MessagePackSerializerOptions options)
		{
			writer.WriteArrayHeader(2);
			writer.Write(value.IsGrabbed);
			writer.Write(value.IconPrefab);
		}

		// Token: 0x0600016C RID: 364 RVA: 0x0000EDA0 File Offset: 0x0000CFA0
		public ItemSourceView.ViewData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			int num = reader.ReadArrayHeader();
			ItemSourceView.ViewData viewData = default(ItemSourceView.ViewData);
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
						viewData.IconPrefab = reader.ReadInt32();
					}
				}
				else
				{
					viewData.IsGrabbed = reader.ReadBoolean();
				}
			}
			int depth = reader.Depth;
			reader.Depth = depth - 1;
			return viewData;
		}
	}
}
