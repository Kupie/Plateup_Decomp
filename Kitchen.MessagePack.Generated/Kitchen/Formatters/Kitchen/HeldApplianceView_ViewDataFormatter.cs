using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x02000067 RID: 103
	public sealed class HeldApplianceView_ViewDataFormatter : IMessagePackFormatter<HeldApplianceView.ViewData>, IMessagePackFormatter
	{
		// Token: 0x0600012C RID: 300 RVA: 0x00009272 File Offset: 0x00007472
		public void Serialize(ref MessagePackWriter writer, HeldApplianceView.ViewData value, MessagePackSerializerOptions options)
		{
			writer.WriteArrayHeader(2);
			writer.Write(value.ID);
			writer.Write(value.DrawUsing);
		}

		// Token: 0x0600012D RID: 301 RVA: 0x00009294 File Offset: 0x00007494
		public HeldApplianceView.ViewData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			int num = reader.ReadArrayHeader();
			HeldApplianceView.ViewData viewData = default(HeldApplianceView.ViewData);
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
						viewData.DrawUsing = reader.ReadInt32();
					}
				}
				else
				{
					viewData.ID = reader.ReadInt32();
				}
			}
			int depth = reader.Depth;
			reader.Depth = depth - 1;
			return viewData;
		}
	}
}
