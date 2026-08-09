using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x0200007F RID: 127
	public sealed class ItemVariableStorageView_ViewDataFormatter : IMessagePackFormatter<ItemVariableStorageView.ViewData>, IMessagePackFormatter
	{
		// Token: 0x06000174 RID: 372 RVA: 0x0000EFD8 File Offset: 0x0000D1D8
		public void Serialize(ref MessagePackWriter writer, ItemVariableStorageView.ViewData value, MessagePackSerializerOptions options)
		{
			IFormatterResolver resolver = options.Resolver;
			writer.WriteArrayHeader(5);
			resolver.GetFormatterWithVerify<ItemVariableStorageView.ItemData>().Serialize(ref writer, value.Item1, options);
			resolver.GetFormatterWithVerify<ItemVariableStorageView.ItemData>().Serialize(ref writer, value.Item2, options);
			resolver.GetFormatterWithVerify<ItemVariableStorageView.ItemData>().Serialize(ref writer, value.Item3, options);
			resolver.GetFormatterWithVerify<ItemVariableStorageView.ItemData>().Serialize(ref writer, value.Item4, options);
			resolver.GetFormatterWithVerify<ItemVariableStorageView.ItemData>().Serialize(ref writer, value.Item5, options);
		}

		// Token: 0x06000175 RID: 373 RVA: 0x0000F050 File Offset: 0x0000D250
		public ItemVariableStorageView.ViewData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			IFormatterResolver resolver = options.Resolver;
			int num = reader.ReadArrayHeader();
			ItemVariableStorageView.ViewData viewData = default(ItemVariableStorageView.ViewData);
			for (int i = 0; i < num; i++)
			{
				switch (i)
				{
				case 0:
					viewData.Item1 = resolver.GetFormatterWithVerify<ItemVariableStorageView.ItemData>().Deserialize(ref reader, options);
					break;
				case 1:
					viewData.Item2 = resolver.GetFormatterWithVerify<ItemVariableStorageView.ItemData>().Deserialize(ref reader, options);
					break;
				case 2:
					viewData.Item3 = resolver.GetFormatterWithVerify<ItemVariableStorageView.ItemData>().Deserialize(ref reader, options);
					break;
				case 3:
					viewData.Item4 = resolver.GetFormatterWithVerify<ItemVariableStorageView.ItemData>().Deserialize(ref reader, options);
					break;
				case 4:
					viewData.Item5 = resolver.GetFormatterWithVerify<ItemVariableStorageView.ItemData>().Deserialize(ref reader, options);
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
