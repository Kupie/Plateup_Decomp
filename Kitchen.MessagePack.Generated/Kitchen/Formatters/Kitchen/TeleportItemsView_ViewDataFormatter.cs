using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x020000DF RID: 223
	public sealed class TeleportItemsView_ViewDataFormatter : IMessagePackFormatter<TeleportItemsView.ViewData>, IMessagePackFormatter
	{
		// Token: 0x06000294 RID: 660 RVA: 0x00013E25 File Offset: 0x00012025
		public void Serialize(ref MessagePackWriter writer, TeleportItemsView.ViewData value, MessagePackSerializerOptions options)
		{
			writer.WriteArrayHeader(3);
			writer.Write(value.HasReceivedTeleport);
			writer.Write(value.HasSentTeleport);
			writer.Write(value.GroupID);
		}

		// Token: 0x06000295 RID: 661 RVA: 0x00013E54 File Offset: 0x00012054
		public TeleportItemsView.ViewData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			int num = reader.ReadArrayHeader();
			TeleportItemsView.ViewData viewData = default(TeleportItemsView.ViewData);
			for (int i = 0; i < num; i++)
			{
				switch (i)
				{
				case 0:
					viewData.HasReceivedTeleport = reader.ReadBoolean();
					break;
				case 1:
					viewData.HasSentTeleport = reader.ReadBoolean();
					break;
				case 2:
					viewData.GroupID = reader.ReadInt32();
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
