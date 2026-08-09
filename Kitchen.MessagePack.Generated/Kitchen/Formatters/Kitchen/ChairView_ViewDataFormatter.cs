using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x02000031 RID: 49
	public sealed class ChairView_ViewDataFormatter : IMessagePackFormatter<ChairView.ViewData>, IMessagePackFormatter
	{
		// Token: 0x0600008A RID: 138 RVA: 0x00006628 File Offset: 0x00004828
		public void Serialize(ref MessagePackWriter writer, ChairView.ViewData value, MessagePackSerializerOptions options)
		{
			writer.WriteArrayHeader(1);
			writer.Write(value.InUse);
		}

		// Token: 0x0600008B RID: 139 RVA: 0x00006640 File Offset: 0x00004840
		public ChairView.ViewData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			int num = reader.ReadArrayHeader();
			ChairView.ViewData viewData = default(ChairView.ViewData);
			for (int i = 0; i < num; i++)
			{
				if (i == 0)
				{
					viewData.InUse = reader.ReadBoolean();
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
