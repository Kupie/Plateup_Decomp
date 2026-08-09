using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x02000095 RID: 149
	public sealed class OpenFrontDoorView_ViewDataFormatter : IMessagePackFormatter<OpenFrontDoorView.ViewData>, IMessagePackFormatter
	{
		// Token: 0x060001B6 RID: 438 RVA: 0x00010300 File Offset: 0x0000E500
		public void Serialize(ref MessagePackWriter writer, OpenFrontDoorView.ViewData value, MessagePackSerializerOptions options)
		{
			writer.WriteArrayHeader(1);
			writer.Write(value.IsOpenTime);
		}

		// Token: 0x060001B7 RID: 439 RVA: 0x00010318 File Offset: 0x0000E518
		public OpenFrontDoorView.ViewData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			int num = reader.ReadArrayHeader();
			OpenFrontDoorView.ViewData viewData = default(OpenFrontDoorView.ViewData);
			for (int i = 0; i < num; i++)
			{
				if (i == 0)
				{
					viewData.IsOpenTime = reader.ReadBoolean();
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
