using System;
using KitchenData;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x020000DE RID: 222
	public sealed class TableIndicatorView_ViewDataFormatter : IMessagePackFormatter<TableIndicatorView.ViewData>, IMessagePackFormatter
	{
		// Token: 0x06000291 RID: 657 RVA: 0x00013CFC File Offset: 0x00011EFC
		public void Serialize(ref MessagePackWriter writer, TableIndicatorView.ViewData value, MessagePackSerializerOptions options)
		{
			IFormatterResolver resolver = options.Resolver;
			writer.WriteArrayHeader(4);
			writer.Write(value.Count);
			resolver.GetFormatterWithVerify<DecorationValues>().Serialize(ref writer, value.Decorations, options);
			writer.Write(value.IsBeingLookedAt);
			resolver.GetFormatterWithVerify<ItemList>().Serialize(ref writer, value.Effectors, options);
		}

		// Token: 0x06000292 RID: 658 RVA: 0x00013D54 File Offset: 0x00011F54
		public TableIndicatorView.ViewData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			IFormatterResolver resolver = options.Resolver;
			int num = reader.ReadArrayHeader();
			TableIndicatorView.ViewData viewData = default(TableIndicatorView.ViewData);
			for (int i = 0; i < num; i++)
			{
				switch (i)
				{
				case 0:
					viewData.Count = reader.ReadInt32();
					break;
				case 1:
					viewData.Decorations = resolver.GetFormatterWithVerify<DecorationValues>().Deserialize(ref reader, options);
					break;
				case 2:
					viewData.IsBeingLookedAt = reader.ReadBoolean();
					break;
				case 3:
					viewData.Effectors = resolver.GetFormatterWithVerify<ItemList>().Deserialize(ref reader, options);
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
