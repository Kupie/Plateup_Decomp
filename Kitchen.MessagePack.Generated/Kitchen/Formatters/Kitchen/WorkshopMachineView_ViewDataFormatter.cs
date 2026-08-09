using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x020000F6 RID: 246
	public sealed class WorkshopMachineView_ViewDataFormatter : IMessagePackFormatter<WorkshopMachineView.ViewData>, IMessagePackFormatter
	{
		// Token: 0x060002D9 RID: 729 RVA: 0x00014E0D File Offset: 0x0001300D
		public void Serialize(ref MessagePackWriter writer, WorkshopMachineView.ViewData value, MessagePackSerializerOptions options)
		{
			writer.WriteArrayHeader(4);
			writer.Write(value.Item1);
			writer.Write(value.Item2);
			writer.Write(value.Item3);
			writer.Write(value.Nonce);
		}

		// Token: 0x060002DA RID: 730 RVA: 0x00014E48 File Offset: 0x00013048
		public WorkshopMachineView.ViewData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			int num = reader.ReadArrayHeader();
			WorkshopMachineView.ViewData viewData = default(WorkshopMachineView.ViewData);
			for (int i = 0; i < num; i++)
			{
				switch (i)
				{
				case 0:
					viewData.Item1 = reader.ReadInt32();
					break;
				case 1:
					viewData.Item2 = reader.ReadInt32();
					break;
				case 2:
					viewData.Item3 = reader.ReadInt32();
					break;
				case 3:
					viewData.Nonce = reader.ReadInt32();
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
