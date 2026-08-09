using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x02000054 RID: 84
	public sealed class ExpTrackView_ViewDataFormatter : IMessagePackFormatter<ExpTrackView.ViewData>, IMessagePackFormatter
	{
		// Token: 0x060000F3 RID: 243 RVA: 0x000083BD File Offset: 0x000065BD
		public void Serialize(ref MessagePackWriter writer, ExpTrackView.ViewData value, MessagePackSerializerOptions options)
		{
			writer.WriteArrayHeader(3);
			writer.Write(value.Level);
			writer.WriteNil();
			writer.Write(value.Experience);
		}

		// Token: 0x060000F4 RID: 244 RVA: 0x000083E4 File Offset: 0x000065E4
		public ExpTrackView.ViewData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			int num = reader.ReadArrayHeader();
			ExpTrackView.ViewData viewData = default(ExpTrackView.ViewData);
			for (int i = 0; i < num; i++)
			{
				if (i != 0)
				{
					if (i != 2)
					{
						reader.Skip();
					}
					else
					{
						viewData.Experience = reader.ReadInt32();
					}
				}
				else
				{
					viewData.Level = reader.ReadInt32();
				}
			}
			int depth = reader.Depth;
			reader.Depth = depth - 1;
			return viewData;
		}
	}
}
