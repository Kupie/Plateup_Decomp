using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x02000044 RID: 68
	public sealed class DiscountDeskView_ViewDataFormatter : IMessagePackFormatter<DiscountDeskView.ViewData>, IMessagePackFormatter
	{
		// Token: 0x060000C3 RID: 195 RVA: 0x00007890 File Offset: 0x00005A90
		public void Serialize(ref MessagePackWriter writer, DiscountDeskView.ViewData value, MessagePackSerializerOptions options)
		{
			writer.WriteArrayHeader(3);
			writer.Write(value.GrantsAmount);
			writer.Write(value.IsLocked);
			writer.Write(value.Show);
		}

		// Token: 0x060000C4 RID: 196 RVA: 0x000078C0 File Offset: 0x00005AC0
		public DiscountDeskView.ViewData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			int num = reader.ReadArrayHeader();
			DiscountDeskView.ViewData viewData = default(DiscountDeskView.ViewData);
			for (int i = 0; i < num; i++)
			{
				switch (i)
				{
				case 0:
					viewData.GrantsAmount = reader.ReadSingle();
					break;
				case 1:
					viewData.IsLocked = reader.ReadBoolean();
					break;
				case 2:
					viewData.Show = reader.ReadBoolean();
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
