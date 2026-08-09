using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x02000034 RID: 52
	public sealed class CompostHeapView_ViewDataFormatter : IMessagePackFormatter<CompostHeapView.ViewData>, IMessagePackFormatter
	{
		// Token: 0x06000093 RID: 147 RVA: 0x0000677C File Offset: 0x0000497C
		public void Serialize(ref MessagePackWriter writer, CompostHeapView.ViewData value, MessagePackSerializerOptions options)
		{
			writer.WriteArrayHeader(1);
			writer.Write(value.Compost);
		}

		// Token: 0x06000094 RID: 148 RVA: 0x00006794 File Offset: 0x00004994
		public CompostHeapView.ViewData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			int num = reader.ReadArrayHeader();
			CompostHeapView.ViewData viewData = default(CompostHeapView.ViewData);
			for (int i = 0; i < num; i++)
			{
				if (i == 0)
				{
					viewData.Compost = reader.ReadInt32();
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
