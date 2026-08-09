using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x020000F5 RID: 245
	public sealed class WorkshopActivatorView_ViewDataFormatter : IMessagePackFormatter<WorkshopActivatorView.ViewData>, IMessagePackFormatter
	{
		// Token: 0x060002D6 RID: 726 RVA: 0x00014D5D File Offset: 0x00012F5D
		public void Serialize(ref MessagePackWriter writer, WorkshopActivatorView.ViewData value, MessagePackSerializerOptions options)
		{
			writer.WriteArrayHeader(2);
			writer.Write(value.IsReady);
			writer.Write(value.IsUnblocked);
		}

		// Token: 0x060002D7 RID: 727 RVA: 0x00014D80 File Offset: 0x00012F80
		public WorkshopActivatorView.ViewData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			int num = reader.ReadArrayHeader();
			WorkshopActivatorView.ViewData viewData = default(WorkshopActivatorView.ViewData);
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
						viewData.IsUnblocked = reader.ReadBoolean();
					}
				}
				else
				{
					viewData.IsReady = reader.ReadBoolean();
				}
			}
			int depth = reader.Depth;
			reader.Depth = depth - 1;
			return viewData;
		}
	}
}
