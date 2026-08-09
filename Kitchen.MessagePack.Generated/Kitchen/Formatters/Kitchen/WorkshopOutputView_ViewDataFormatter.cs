using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x020000F7 RID: 247
	public sealed class WorkshopOutputView_ViewDataFormatter : IMessagePackFormatter<WorkshopOutputView.ViewData>, IMessagePackFormatter
	{
		// Token: 0x060002DC RID: 732 RVA: 0x00014F02 File Offset: 0x00013102
		public void Serialize(ref MessagePackWriter writer, WorkshopOutputView.ViewData value, MessagePackSerializerOptions options)
		{
			writer.WriteArrayHeader(1);
			writer.Write(value.Nonce);
		}

		// Token: 0x060002DD RID: 733 RVA: 0x00014F18 File Offset: 0x00013118
		public WorkshopOutputView.ViewData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			int num = reader.ReadArrayHeader();
			WorkshopOutputView.ViewData viewData = default(WorkshopOutputView.ViewData);
			for (int i = 0; i < num; i++)
			{
				if (i == 0)
				{
					viewData.Nonce = reader.ReadInt32();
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
