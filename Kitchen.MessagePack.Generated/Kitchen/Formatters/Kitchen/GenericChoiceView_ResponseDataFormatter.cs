using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x0200005D RID: 93
	public sealed class GenericChoiceView_ResponseDataFormatter : IMessagePackFormatter<GenericChoiceView.ResponseData>, IMessagePackFormatter
	{
		// Token: 0x0600010E RID: 270 RVA: 0x00008951 File Offset: 0x00006B51
		public void Serialize(ref MessagePackWriter writer, GenericChoiceView.ResponseData value, MessagePackSerializerOptions options)
		{
			IFormatterResolver resolver = options.Resolver;
			writer.WriteArrayHeader(1);
			resolver.GetFormatterWithVerify<GenericChoiceDecision>().Serialize(ref writer, value.Choice, options);
		}

		// Token: 0x0600010F RID: 271 RVA: 0x00008974 File Offset: 0x00006B74
		public GenericChoiceView.ResponseData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			IFormatterResolver resolver = options.Resolver;
			int num = reader.ReadArrayHeader();
			GenericChoiceView.ResponseData responseData = default(GenericChoiceView.ResponseData);
			for (int i = 0; i < num; i++)
			{
				if (i == 0)
				{
					responseData.Choice = resolver.GetFormatterWithVerify<GenericChoiceDecision>().Deserialize(ref reader, options);
				}
				else
				{
					reader.Skip();
				}
			}
			int depth = reader.Depth;
			reader.Depth = depth - 1;
			return responseData;
		}
	}
}
