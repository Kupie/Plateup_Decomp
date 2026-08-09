using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x02000048 RID: 72
	public sealed class DishSelectionIndicator_ViewDataFormatter : IMessagePackFormatter<DishSelectionIndicator.ViewData>, IMessagePackFormatter
	{
		// Token: 0x060000CF RID: 207 RVA: 0x00007B35 File Offset: 0x00005D35
		public void Serialize(ref MessagePackWriter writer, DishSelectionIndicator.ViewData value, MessagePackSerializerOptions options)
		{
			writer.WriteArrayHeader(2);
			writer.WriteNil();
			writer.Write(value.Player);
		}

		// Token: 0x060000D0 RID: 208 RVA: 0x00007B50 File Offset: 0x00005D50
		public DishSelectionIndicator.ViewData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			int num = reader.ReadArrayHeader();
			DishSelectionIndicator.ViewData viewData = default(DishSelectionIndicator.ViewData);
			for (int i = 0; i < num; i++)
			{
				if (i == 1)
				{
					viewData.Player = reader.ReadInt32();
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
