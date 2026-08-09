using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x02000017 RID: 23
	public sealed class BlueprintDeskView_ViewDataFormatter : IMessagePackFormatter<BlueprintDeskView.ViewData>, IMessagePackFormatter
	{
		// Token: 0x0600003C RID: 60 RVA: 0x00005109 File Offset: 0x00003309
		public void Serialize(ref MessagePackWriter writer, BlueprintDeskView.ViewData value, MessagePackSerializerOptions options)
		{
			writer.WriteArrayHeader(3);
			writer.Write(value.GrantsBlueprint);
			writer.Write(value.IsLocked);
			writer.Write(value.Show);
		}

		// Token: 0x0600003D RID: 61 RVA: 0x00005138 File Offset: 0x00003338
		public BlueprintDeskView.ViewData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			int num = reader.ReadArrayHeader();
			BlueprintDeskView.ViewData viewData = default(BlueprintDeskView.ViewData);
			for (int i = 0; i < num; i++)
			{
				switch (i)
				{
				case 0:
					viewData.GrantsBlueprint = reader.ReadInt32();
					break;
				case 1:
					viewData.IsLocked = reader.ReadBoolean();
					break;
				case 2:
					viewData.Show = reader.ReadBoolean();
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
