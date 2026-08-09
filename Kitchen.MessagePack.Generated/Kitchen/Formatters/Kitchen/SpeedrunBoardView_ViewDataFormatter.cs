using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x020000D3 RID: 211
	public sealed class SpeedrunBoardView_ViewDataFormatter : IMessagePackFormatter<SpeedrunBoardView.ViewData>, IMessagePackFormatter
	{
		// Token: 0x06000270 RID: 624 RVA: 0x00013584 File Offset: 0x00011784
		public void Serialize(ref MessagePackWriter writer, SpeedrunBoardView.ViewData value, MessagePackSerializerOptions options)
		{
			writer.WriteArrayHeader(3);
			writer.Write(value.Valid);
			writer.Write(value.Percentile);
			writer.Write(value.DurationMilliseconds);
		}

		// Token: 0x06000271 RID: 625 RVA: 0x000135B4 File Offset: 0x000117B4
		public SpeedrunBoardView.ViewData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			int num = reader.ReadArrayHeader();
			SpeedrunBoardView.ViewData viewData = default(SpeedrunBoardView.ViewData);
			for (int i = 0; i < num; i++)
			{
				switch (i)
				{
				case 0:
					viewData.Valid = reader.ReadBoolean();
					break;
				case 1:
					viewData.Percentile = reader.ReadSingle();
					break;
				case 2:
					viewData.DurationMilliseconds = reader.ReadInt32();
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
