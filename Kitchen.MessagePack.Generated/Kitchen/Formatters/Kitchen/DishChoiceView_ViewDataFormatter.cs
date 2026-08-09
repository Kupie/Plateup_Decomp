using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x02000045 RID: 69
	public sealed class DishChoiceView_ViewDataFormatter : IMessagePackFormatter<DishChoiceView.ViewData>, IMessagePackFormatter
	{
		// Token: 0x060000C6 RID: 198 RVA: 0x00007967 File Offset: 0x00005B67
		public void Serialize(ref MessagePackWriter writer, DishChoiceView.ViewData value, MessagePackSerializerOptions options)
		{
			writer.WriteArrayHeader(1);
			writer.Write(value.Dish);
		}

		// Token: 0x060000C7 RID: 199 RVA: 0x0000797C File Offset: 0x00005B7C
		public DishChoiceView.ViewData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			int num = reader.ReadArrayHeader();
			DishChoiceView.ViewData viewData = default(DishChoiceView.ViewData);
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
