using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x020000BF RID: 191
	public sealed class RestartDayPopup_SPopupFormatter : IMessagePackFormatter<RestartDayPopup.SPopup>, IMessagePackFormatter
	{
		// Token: 0x06000234 RID: 564 RVA: 0x0001273D File Offset: 0x0001093D
		public void Serialize(ref MessagePackWriter writer, RestartDayPopup.SPopup value, MessagePackSerializerOptions options)
		{
			IFormatterResolver resolver = options.Resolver;
			writer.WriteArrayHeader(1);
			resolver.GetFormatterWithVerify<LossReason>().Serialize(ref writer, value.Reason, options);
		}

		// Token: 0x06000235 RID: 565 RVA: 0x00012760 File Offset: 0x00010960
		public RestartDayPopup.SPopup Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			IFormatterResolver resolver = options.Resolver;
			int num = reader.ReadArrayHeader();
			RestartDayPopup.SPopup spopup = default(RestartDayPopup.SPopup);
			for (int i = 0; i < num; i++)
			{
				if (i == 0)
				{
					spopup.Reason = resolver.GetFormatterWithVerify<LossReason>().Deserialize(ref reader, options);
				}
				else
				{
					reader.Skip();
				}
			}
			int depth = reader.Depth;
			reader.Depth = depth - 1;
			return spopup;
		}
	}
}
