using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x02000062 RID: 98
	public sealed class GhostChairView_ViewDataFormatter : IMessagePackFormatter<GhostChairView.ViewData>, IMessagePackFormatter
	{
		// Token: 0x0600011D RID: 285 RVA: 0x00008DC6 File Offset: 0x00006FC6
		public void Serialize(ref MessagePackWriter writer, GhostChairView.ViewData value, MessagePackSerializerOptions options)
		{
			writer.WriteArrayHeader(2);
			writer.Write(value.IsDisabled);
			writer.Write(value.IsPathable);
		}

		// Token: 0x0600011E RID: 286 RVA: 0x00008DE8 File Offset: 0x00006FE8
		public GhostChairView.ViewData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			int num = reader.ReadArrayHeader();
			GhostChairView.ViewData viewData = default(GhostChairView.ViewData);
			for (int i = 0; i < num; i++)
			{
				if (i != 0)
				{
					if (i != 1)
					{
						reader.Skip();
					}
					else
					{
						viewData.IsPathable = reader.ReadBoolean();
					}
				}
				else
				{
					viewData.IsDisabled = reader.ReadBoolean();
				}
			}
			int depth = reader.Depth;
			reader.Depth = depth - 1;
			return viewData;
		}
	}
}
