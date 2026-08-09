using System;
using MessagePack;
using MessagePack.Formatters;
using Unity.Collections;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x02000061 RID: 97
	public sealed class GenericPromptIndicatorView_ViewDataFormatter : IMessagePackFormatter<GenericPromptIndicatorView.ViewData>, IMessagePackFormatter
	{
		// Token: 0x0600011A RID: 282 RVA: 0x00008CC5 File Offset: 0x00006EC5
		public void Serialize(ref MessagePackWriter writer, GenericPromptIndicatorView.ViewData value, MessagePackSerializerOptions options)
		{
			IFormatterResolver resolver = options.Resolver;
			writer.WriteArrayHeader(3);
			resolver.GetFormatterWithVerify<InputIndicatorMessage>().Serialize(ref writer, value.Message, options);
			writer.Write(value.OpenPromptFor);
			resolver.GetFormatterWithVerify<FixedString64>().Serialize(ref writer, value.AdditionalInfo, options);
		}

		// Token: 0x0600011B RID: 283 RVA: 0x00008D08 File Offset: 0x00006F08
		public GenericPromptIndicatorView.ViewData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			IFormatterResolver resolver = options.Resolver;
			int num = reader.ReadArrayHeader();
			GenericPromptIndicatorView.ViewData viewData = default(GenericPromptIndicatorView.ViewData);
			for (int i = 0; i < num; i++)
			{
				switch (i)
				{
				case 0:
					viewData.Message = resolver.GetFormatterWithVerify<InputIndicatorMessage>().Deserialize(ref reader, options);
					break;
				case 1:
					viewData.OpenPromptFor = reader.ReadInt32();
					break;
				case 2:
					viewData.AdditionalInfo = resolver.GetFormatterWithVerify<FixedString64>().Deserialize(ref reader, options);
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
