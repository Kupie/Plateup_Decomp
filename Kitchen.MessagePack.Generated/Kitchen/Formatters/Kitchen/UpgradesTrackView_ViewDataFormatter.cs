using System;
using KitchenData;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x020000EB RID: 235
	public sealed class UpgradesTrackView_ViewDataFormatter : IMessagePackFormatter<UpgradesTrackView.ViewData>, IMessagePackFormatter
	{
		// Token: 0x060002B8 RID: 696 RVA: 0x000147F1 File Offset: 0x000129F1
		public void Serialize(ref MessagePackWriter writer, UpgradesTrackView.ViewData value, MessagePackSerializerOptions options)
		{
			IFormatterResolver resolver = options.Resolver;
			writer.WriteArrayHeader(3);
			writer.Write(value.Level);
			resolver.GetFormatterWithVerify<DataObjectList>().Serialize(ref writer, value.DishIDs, options);
			resolver.GetFormatterWithVerify<DataObjectList>().Serialize(ref writer, value.DishHeats, options);
		}

		// Token: 0x060002B9 RID: 697 RVA: 0x00014834 File Offset: 0x00012A34
		public UpgradesTrackView.ViewData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			IFormatterResolver resolver = options.Resolver;
			int num = reader.ReadArrayHeader();
			UpgradesTrackView.ViewData viewData = default(UpgradesTrackView.ViewData);
			for (int i = 0; i < num; i++)
			{
				switch (i)
				{
				case 0:
					viewData.Level = reader.ReadInt32();
					break;
				case 1:
					viewData.DishIDs = resolver.GetFormatterWithVerify<DataObjectList>().Deserialize(ref reader, options);
					break;
				case 2:
					viewData.DishHeats = resolver.GetFormatterWithVerify<DataObjectList>().Deserialize(ref reader, options);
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
