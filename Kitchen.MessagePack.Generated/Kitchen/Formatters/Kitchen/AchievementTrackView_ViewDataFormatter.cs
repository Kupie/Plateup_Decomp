using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x0200000A RID: 10
	public sealed class AchievementTrackView_ViewDataFormatter : IMessagePackFormatter<AchievementTrackView.ViewData>, IMessagePackFormatter
	{
		// Token: 0x06000015 RID: 21 RVA: 0x000045C4 File Offset: 0x000027C4
		public void Serialize(ref MessagePackWriter writer, AchievementTrackView.ViewData value, MessagePackSerializerOptions options)
		{
			writer.WriteArrayHeader(2);
			writer.Write(value.Current);
			writer.Write(value.Total);
		}

		// Token: 0x06000016 RID: 22 RVA: 0x000045E8 File Offset: 0x000027E8
		public AchievementTrackView.ViewData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			int num = reader.ReadArrayHeader();
			AchievementTrackView.ViewData viewData = default(AchievementTrackView.ViewData);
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
						viewData.Total = reader.ReadInt32();
					}
				}
				else
				{
					viewData.Current = reader.ReadInt32();
				}
			}
			int depth = reader.Depth;
			reader.Depth = depth - 1;
			return viewData;
		}
	}
}
