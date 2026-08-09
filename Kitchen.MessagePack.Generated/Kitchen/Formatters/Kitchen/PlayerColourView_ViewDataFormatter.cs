using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x020000AB RID: 171
	public sealed class PlayerColourView_ViewDataFormatter : IMessagePackFormatter<PlayerColourView.ViewData>, IMessagePackFormatter
	{
		// Token: 0x060001F8 RID: 504 RVA: 0x0001163B File Offset: 0x0000F83B
		public void Serialize(ref MessagePackWriter writer, PlayerColourView.ViewData value, MessagePackSerializerOptions options)
		{
			writer.WriteArrayHeader(1);
			writer.Write(value.PlayerID);
		}

		// Token: 0x060001F9 RID: 505 RVA: 0x00011650 File Offset: 0x0000F850
		public PlayerColourView.ViewData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			int num = reader.ReadArrayHeader();
			PlayerColourView.ViewData viewData = default(PlayerColourView.ViewData);
			for (int i = 0; i < num; i++)
			{
				if (i == 0)
				{
					viewData.PlayerID = reader.ReadInt32();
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
