using System;
using Kitchen.Layouts;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x02000086 RID: 134
	public sealed class LayoutView_InitialViewDataFormatter : IMessagePackFormatter<LayoutView.InitialViewData>, IMessagePackFormatter
	{
		// Token: 0x06000189 RID: 393 RVA: 0x0000F674 File Offset: 0x0000D874
		public void Serialize(ref MessagePackWriter writer, LayoutView.InitialViewData value, MessagePackSerializerOptions options)
		{
			IFormatterResolver resolver = options.Resolver;
			writer.WriteArrayHeader(1);
			resolver.GetFormatterWithVerify<LayoutBlueprint>().Serialize(ref writer, value.Floorplan, options);
		}

		// Token: 0x0600018A RID: 394 RVA: 0x0000F698 File Offset: 0x0000D898
		public LayoutView.InitialViewData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			IFormatterResolver resolver = options.Resolver;
			int num = reader.ReadArrayHeader();
			LayoutView.InitialViewData initialViewData = default(LayoutView.InitialViewData);
			for (int i = 0; i < num; i++)
			{
				if (i == 0)
				{
					initialViewData.Floorplan = resolver.GetFormatterWithVerify<LayoutBlueprint>().Deserialize(ref reader, options);
				}
				else
				{
					reader.Skip();
				}
			}
			int depth = reader.Depth;
			reader.Depth = depth - 1;
			return initialViewData;
		}
	}
}
