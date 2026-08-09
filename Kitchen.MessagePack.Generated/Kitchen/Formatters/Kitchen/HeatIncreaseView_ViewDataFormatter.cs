using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x02000065 RID: 101
	public sealed class HeatIncreaseView_ViewDataFormatter : IMessagePackFormatter<HeatIncreaseView.ViewData>, IMessagePackFormatter
	{
		// Token: 0x06000126 RID: 294 RVA: 0x0000905B File Offset: 0x0000725B
		public void Serialize(ref MessagePackWriter writer, HeatIncreaseView.ViewData value, MessagePackSerializerOptions options)
		{
			writer.WriteArrayHeader(3);
			writer.Write(value.NewHeatLevel);
			writer.Write(value.Dish);
			writer.Write(value.HasHeat);
		}

		// Token: 0x06000127 RID: 295 RVA: 0x00009088 File Offset: 0x00007288
		public HeatIncreaseView.ViewData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			int num = reader.ReadArrayHeader();
			HeatIncreaseView.ViewData viewData = default(HeatIncreaseView.ViewData);
			for (int i = 0; i < num; i++)
			{
				switch (i)
				{
				case 0:
					viewData.NewHeatLevel = reader.ReadInt32();
					break;
				case 1:
					viewData.Dish = reader.ReadInt32();
					break;
				case 2:
					viewData.HasHeat = reader.ReadBoolean();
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
