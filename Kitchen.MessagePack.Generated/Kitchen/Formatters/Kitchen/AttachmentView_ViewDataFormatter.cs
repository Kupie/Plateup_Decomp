using System;
using MessagePack;
using MessagePack.Formatters;
using Unity.Collections;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x02000014 RID: 20
	public sealed class AttachmentView_ViewDataFormatter : IMessagePackFormatter<AttachmentView.ViewData>, IMessagePackFormatter
	{
		// Token: 0x06000033 RID: 51 RVA: 0x00004EB0 File Offset: 0x000030B0
		public void Serialize(ref MessagePackWriter writer, AttachmentView.ViewData value, MessagePackSerializerOptions options)
		{
			IFormatterResolver resolver = options.Resolver;
			writer.WriteArrayHeader(3);
			resolver.GetFormatterWithVerify<FixedListInt64>().Serialize(ref writer, value.Attachments, options);
			resolver.GetFormatterWithVerify<FixedListInt64>().Serialize(ref writer, value.Active, options);
			resolver.GetFormatterWithVerify<Orientation>().Serialize(ref writer, value.ActiveChairs, options);
		}

		// Token: 0x06000034 RID: 52 RVA: 0x00004F04 File Offset: 0x00003104
		public AttachmentView.ViewData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			IFormatterResolver resolver = options.Resolver;
			int num = reader.ReadArrayHeader();
			AttachmentView.ViewData viewData = default(AttachmentView.ViewData);
			for (int i = 0; i < num; i++)
			{
				switch (i)
				{
				case 0:
					viewData.Attachments = resolver.GetFormatterWithVerify<FixedListInt64>().Deserialize(ref reader, options);
					break;
				case 1:
					viewData.Active = resolver.GetFormatterWithVerify<FixedListInt64>().Deserialize(ref reader, options);
					break;
				case 2:
					viewData.ActiveChairs = resolver.GetFormatterWithVerify<Orientation>().Deserialize(ref reader, options);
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
