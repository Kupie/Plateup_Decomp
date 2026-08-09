using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x02000066 RID: 102
	public sealed class HeatSelectorView_ViewDataFormatter : IMessagePackFormatter<HeatSelectorView.ViewData>, IMessagePackFormatter
	{
		// Token: 0x06000129 RID: 297 RVA: 0x00009130 File Offset: 0x00007330
		public void Serialize(ref MessagePackWriter writer, HeatSelectorView.ViewData value, MessagePackSerializerOptions options)
		{
			writer.WriteArrayHeader(6);
			writer.Write(value.Dish);
			writer.Write(value.CurrentHeat);
			writer.Write(value.MaxHeat);
			writer.Write(value.MinHeat);
			writer.Write(value.BeingLookedAt);
			writer.Write(value.HasAnyHeat);
		}

		// Token: 0x0600012A RID: 298 RVA: 0x0000918C File Offset: 0x0000738C
		public HeatSelectorView.ViewData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			int num = reader.ReadArrayHeader();
			HeatSelectorView.ViewData viewData = default(HeatSelectorView.ViewData);
			for (int i = 0; i < num; i++)
			{
				switch (i)
				{
				case 0:
					viewData.Dish = reader.ReadInt32();
					break;
				case 1:
					viewData.CurrentHeat = reader.ReadInt32();
					break;
				case 2:
					viewData.MaxHeat = reader.ReadInt32();
					break;
				case 3:
					viewData.MinHeat = reader.ReadInt32();
					break;
				case 4:
					viewData.BeingLookedAt = reader.ReadBoolean();
					break;
				case 5:
					viewData.HasAnyHeat = reader.ReadBoolean();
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
