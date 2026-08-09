using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x020000AA RID: 170
	public sealed class PlantView_ViewDataFormatter : IMessagePackFormatter<PlantView.ViewData>, IMessagePackFormatter
	{
		// Token: 0x060001F5 RID: 501 RVA: 0x00011566 File Offset: 0x0000F766
		public void Serialize(ref MessagePackWriter writer, PlantView.ViewData value, MessagePackSerializerOptions options)
		{
			writer.WriteArrayHeader(3);
			writer.Write(value.Plant);
			writer.Write(value.Stage);
			writer.Write(value.HasCompost);
		}

		// Token: 0x060001F6 RID: 502 RVA: 0x00011594 File Offset: 0x0000F794
		public PlantView.ViewData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			int num = reader.ReadArrayHeader();
			PlantView.ViewData viewData = default(PlantView.ViewData);
			for (int i = 0; i < num; i++)
			{
				switch (i)
				{
				case 0:
					viewData.Plant = reader.ReadInt32();
					break;
				case 1:
					viewData.Stage = reader.ReadInt32();
					break;
				case 2:
					viewData.HasCompost = reader.ReadBoolean();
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
