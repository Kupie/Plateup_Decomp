using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x02000021 RID: 33
	public sealed class CLocationPopupRequestFormatter : IMessagePackFormatter<CLocationPopupRequest>, IMessagePackFormatter
	{
		// Token: 0x0600005A RID: 90 RVA: 0x00005AA6 File Offset: 0x00003CA6
		public void Serialize(ref MessagePackWriter writer, CLocationPopupRequest value, MessagePackSerializerOptions options)
		{
			IFormatterResolver resolver = options.Resolver;
			writer.WriteArrayHeader(1);
			resolver.GetFormatterWithVerify<CLocationChoice>().Serialize(ref writer, value.Location, options);
		}

		// Token: 0x0600005B RID: 91 RVA: 0x00005AC8 File Offset: 0x00003CC8
		public CLocationPopupRequest Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			IFormatterResolver resolver = options.Resolver;
			int num = reader.ReadArrayHeader();
			CLocationPopupRequest clocationPopupRequest = default(CLocationPopupRequest);
			for (int i = 0; i < num; i++)
			{
				if (i == 0)
				{
					clocationPopupRequest.Location = resolver.GetFormatterWithVerify<CLocationChoice>().Deserialize(ref reader, options);
				}
				else
				{
					reader.Skip();
				}
			}
			int depth = reader.Depth;
			reader.Depth = depth - 1;
			return clocationPopupRequest;
		}
	}
}
