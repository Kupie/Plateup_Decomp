using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x020000D0 RID: 208
	public sealed class SettingSelectorView_ViewDataFormatter : IMessagePackFormatter<SettingSelectorView.ViewData>, IMessagePackFormatter
	{
		// Token: 0x06000267 RID: 615 RVA: 0x000132F4 File Offset: 0x000114F4
		public void Serialize(ref MessagePackWriter writer, SettingSelectorView.ViewData value, MessagePackSerializerOptions options)
		{
			writer.WriteArrayHeader(2);
			writer.Write(value.SettingID);
			writer.Write(value.BeingLookedAt);
		}

		// Token: 0x06000268 RID: 616 RVA: 0x00013318 File Offset: 0x00011518
		public SettingSelectorView.ViewData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			int num = reader.ReadArrayHeader();
			SettingSelectorView.ViewData viewData = default(SettingSelectorView.ViewData);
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
						viewData.BeingLookedAt = reader.ReadBoolean();
					}
				}
				else
				{
					viewData.SettingID = reader.ReadInt32();
				}
			}
			int depth = reader.Depth;
			reader.Depth = depth - 1;
			return viewData;
		}
	}
}
