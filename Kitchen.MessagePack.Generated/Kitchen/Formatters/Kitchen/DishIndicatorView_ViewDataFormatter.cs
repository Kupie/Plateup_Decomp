using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x02000046 RID: 70
	public sealed class DishIndicatorView_ViewDataFormatter : IMessagePackFormatter<DishIndicatorView.ViewData>, IMessagePackFormatter
	{
		// Token: 0x060000C9 RID: 201 RVA: 0x000079F4 File Offset: 0x00005BF4
		public void Serialize(ref MessagePackWriter writer, DishIndicatorView.ViewData value, MessagePackSerializerOptions options)
		{
			writer.WriteArrayHeader(1);
			writer.Write(value.Dish);
		}

		// Token: 0x060000CA RID: 202 RVA: 0x00007A0C File Offset: 0x00005C0C
		public DishIndicatorView.ViewData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			int num = reader.ReadArrayHeader();
			DishIndicatorView.ViewData viewData = default(DishIndicatorView.ViewData);
			for (int i = 0; i < num; i++)
			{
				if (i == 0)
				{
					viewData.Dish = reader.ReadInt32();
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
