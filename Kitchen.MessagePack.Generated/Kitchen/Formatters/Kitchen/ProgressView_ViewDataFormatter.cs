using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x020000BB RID: 187
	public sealed class ProgressView_ViewDataFormatter : IMessagePackFormatter<ProgressView.ViewData>, IMessagePackFormatter
	{
		// Token: 0x06000228 RID: 552 RVA: 0x00012374 File Offset: 0x00010574
		public void Serialize(ref MessagePackWriter writer, ProgressView.ViewData value, MessagePackSerializerOptions options)
		{
			writer.WriteArrayHeader(5);
			writer.Write(value.IsBad);
			writer.Write(value.Progress);
			writer.Write(value.Process);
			writer.Write(value.UnknownLength);
			writer.Write(value.CurrentChange);
		}

		// Token: 0x06000229 RID: 553 RVA: 0x000123C4 File Offset: 0x000105C4
		public ProgressView.ViewData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			int num = reader.ReadArrayHeader();
			ProgressView.ViewData viewData = default(ProgressView.ViewData);
			for (int i = 0; i < num; i++)
			{
				switch (i)
				{
				case 0:
					viewData.IsBad = reader.ReadBoolean();
					break;
				case 1:
					viewData.Progress = reader.ReadSingle();
					break;
				case 2:
					viewData.Process = reader.ReadInt32();
					break;
				case 3:
					viewData.UnknownLength = reader.ReadBoolean();
					break;
				case 4:
					viewData.CurrentChange = reader.ReadSingle();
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
