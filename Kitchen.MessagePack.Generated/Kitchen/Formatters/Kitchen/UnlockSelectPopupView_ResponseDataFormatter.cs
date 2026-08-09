using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x020000E8 RID: 232
	public sealed class UnlockSelectPopupView_ResponseDataFormatter : IMessagePackFormatter<UnlockSelectPopupView.ResponseData>, IMessagePackFormatter
	{
		// Token: 0x060002AF RID: 687 RVA: 0x0001440E File Offset: 0x0001260E
		public void Serialize(ref MessagePackWriter writer, UnlockSelectPopupView.ResponseData value, MessagePackSerializerOptions options)
		{
			IFormatterResolver resolver = options.Resolver;
			writer.WriteArrayHeader(1);
			resolver.GetFormatterWithVerify<UnlockSelectPopupView.Choice>().Serialize(ref writer, value.Consensus, options);
		}

		// Token: 0x060002B0 RID: 688 RVA: 0x00014430 File Offset: 0x00012630
		public UnlockSelectPopupView.ResponseData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			IFormatterResolver resolver = options.Resolver;
			int num = reader.ReadArrayHeader();
			UnlockSelectPopupView.ResponseData responseData = default(UnlockSelectPopupView.ResponseData);
			for (int i = 0; i < num; i++)
			{
				if (i == 0)
				{
					responseData.Consensus = resolver.GetFormatterWithVerify<UnlockSelectPopupView.Choice>().Deserialize(ref reader, options);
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
