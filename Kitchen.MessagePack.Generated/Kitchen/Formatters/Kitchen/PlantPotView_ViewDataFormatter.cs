using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x020000A9 RID: 169
	public sealed class PlantPotView_ViewDataFormatter : IMessagePackFormatter<PlantPotView.ViewData>, IMessagePackFormatter
	{
		// Token: 0x060001F2 RID: 498 RVA: 0x000114B0 File Offset: 0x0000F6B0
		public void Serialize(ref MessagePackWriter writer, PlantPotView.ViewData value, MessagePackSerializerOptions options)
		{
			writer.WriteArrayHeader(3);
			writer.WriteNil();
			writer.Write(value.Strength);
			writer.Write(value.PlantID);
		}

		// Token: 0x060001F3 RID: 499 RVA: 0x000114D8 File Offset: 0x0000F6D8
		public PlantPotView.ViewData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			int num = reader.ReadArrayHeader();
			PlantPotView.ViewData viewData = default(PlantPotView.ViewData);
			for (int i = 0; i < num; i++)
			{
				if (i != 1)
				{
					if (i != 2)
					{
						reader.Skip();
					}
					else
					{
						viewData.PlantID = reader.ReadInt32();
					}
				}
				else
				{
					viewData.Strength = reader.ReadSingle();
				}
			}
			int depth = reader.Depth;
			reader.Depth = depth - 1;
			return viewData;
		}
	}
}
