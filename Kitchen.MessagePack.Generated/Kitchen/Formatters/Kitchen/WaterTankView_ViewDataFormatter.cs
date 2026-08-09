using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x020000F3 RID: 243
	public sealed class WaterTankView_ViewDataFormatter : IMessagePackFormatter<WaterTankView.ViewData>, IMessagePackFormatter
	{
		// Token: 0x060002D0 RID: 720 RVA: 0x00014C03 File Offset: 0x00012E03
		public void Serialize(ref MessagePackWriter writer, WaterTankView.ViewData value, MessagePackSerializerOptions options)
		{
			writer.WriteArrayHeader(1);
			writer.Write(value.Water);
		}

		// Token: 0x060002D1 RID: 721 RVA: 0x00014C18 File Offset: 0x00012E18
		public WaterTankView.ViewData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			int num = reader.ReadArrayHeader();
			WaterTankView.ViewData viewData = default(WaterTankView.ViewData);
			for (int i = 0; i < num; i++)
			{
				if (i == 0)
				{
					viewData.Water = reader.ReadInt32();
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
