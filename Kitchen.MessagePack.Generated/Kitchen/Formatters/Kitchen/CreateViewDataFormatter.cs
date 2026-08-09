using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x0200003E RID: 62
	public sealed class CreateViewDataFormatter : IMessagePackFormatter<CreateViewData>, IMessagePackFormatter
	{
		// Token: 0x060000B1 RID: 177 RVA: 0x00006EDF File Offset: 0x000050DF
		public void Serialize(ref MessagePackWriter writer, CreateViewData value, MessagePackSerializerOptions options)
		{
			IFormatterResolver resolver = options.Resolver;
			writer.WriteArrayHeader(3);
			resolver.GetFormatterWithVerify<ViewType>().Serialize(ref writer, value.ViewType, options);
			resolver.GetFormatterWithVerify<ViewMode>().Serialize(ref writer, value.ViewMode, options);
			writer.Write(value.IsRedraw);
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x00006F20 File Offset: 0x00005120
		public CreateViewData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			IFormatterResolver resolver = options.Resolver;
			int num = reader.ReadArrayHeader();
			CreateViewData createViewData = default(CreateViewData);
			for (int i = 0; i < num; i++)
			{
				switch (i)
				{
				case 0:
					createViewData.ViewType = resolver.GetFormatterWithVerify<ViewType>().Deserialize(ref reader, options);
					break;
				case 1:
					createViewData.ViewMode = resolver.GetFormatterWithVerify<ViewMode>().Deserialize(ref reader, options);
					break;
				case 2:
					createViewData.IsRedraw = reader.ReadBoolean();
					break;
				default:
					reader.Skip();
					break;
				}
			}
			int depth = reader.Depth;
			reader.Depth = depth - 1;
			return createViewData;
		}
	}
}
