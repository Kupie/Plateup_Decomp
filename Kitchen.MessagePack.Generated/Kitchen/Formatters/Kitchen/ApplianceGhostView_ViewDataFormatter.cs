using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x0200000D RID: 13
	public sealed class ApplianceGhostView_ViewDataFormatter : IMessagePackFormatter<ApplianceGhostView.ViewData>, IMessagePackFormatter
	{
		// Token: 0x0600001E RID: 30 RVA: 0x000047EC File Offset: 0x000029EC
		public void Serialize(ref MessagePackWriter writer, ApplianceGhostView.ViewData value, MessagePackSerializerOptions options)
		{
			writer.WriteArrayHeader(3);
			writer.Write(value.ApplianceID);
			writer.Write(value.IsHappy);
			writer.Write(value.IsSale);
		}

		// Token: 0x0600001F RID: 31 RVA: 0x0000481C File Offset: 0x00002A1C
		public ApplianceGhostView.ViewData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			int num = reader.ReadArrayHeader();
			ApplianceGhostView.ViewData viewData = default(ApplianceGhostView.ViewData);
			for (int i = 0; i < num; i++)
			{
				switch (i)
				{
				case 0:
					viewData.ApplianceID = reader.ReadInt32();
					break;
				case 1:
					viewData.IsHappy = reader.ReadBoolean();
					break;
				case 2:
					viewData.IsSale = reader.ReadBoolean();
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
