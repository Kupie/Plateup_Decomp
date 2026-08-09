using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x020000CF RID: 207
	public sealed class SetShoesView_ViewDataFormatter : IMessagePackFormatter<SetShoesView.ViewData>, IMessagePackFormatter
	{
		// Token: 0x06000264 RID: 612 RVA: 0x00013265 File Offset: 0x00011465
		public void Serialize(ref MessagePackWriter writer, SetShoesView.ViewData value, MessagePackSerializerOptions options)
		{
			writer.WriteArrayHeader(1);
			writer.Write(value.Available);
		}

		// Token: 0x06000265 RID: 613 RVA: 0x0001327C File Offset: 0x0001147C
		public SetShoesView.ViewData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			int num = reader.ReadArrayHeader();
			SetShoesView.ViewData viewData = default(SetShoesView.ViewData);
			for (int i = 0; i < num; i++)
			{
				if (i == 0)
				{
					viewData.Available = reader.ReadInt32();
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
