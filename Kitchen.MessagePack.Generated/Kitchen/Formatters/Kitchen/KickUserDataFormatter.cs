using System;
using Controllers;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x02000082 RID: 130
	public sealed class KickUserDataFormatter : IMessagePackFormatter<KickUserData>, IMessagePackFormatter
	{
		// Token: 0x0600017D RID: 381 RVA: 0x0000F2A2 File Offset: 0x0000D4A2
		public void Serialize(ref MessagePackWriter writer, KickUserData value, MessagePackSerializerOptions options)
		{
			IFormatterResolver resolver = options.Resolver;
			writer.WriteArrayHeader(2);
			resolver.GetFormatterWithVerify<KickReason>().Serialize(ref writer, value.Reason, options);
			resolver.GetFormatterWithVerify<SourceIdentifier>().Serialize(ref writer, value.Target, options);
		}

		// Token: 0x0600017E RID: 382 RVA: 0x0000F2D8 File Offset: 0x0000D4D8
		public KickUserData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			IFormatterResolver resolver = options.Resolver;
			int num = reader.ReadArrayHeader();
			KickUserData kickUserData = default(KickUserData);
			for (int i = 0; i < num; i++)
			{
				if (i != 0)
				{
					if (i != 1)
					{
						reader.Skip();
					}
					else
					{
						kickUserData.Target = resolver.GetFormatterWithVerify<SourceIdentifier>().Deserialize(ref reader, options);
					}
				}
				else
				{
					kickUserData.Reason = resolver.GetFormatterWithVerify<KickReason>().Deserialize(ref reader, options);
				}
			}
			int depth = reader.Depth;
			reader.Depth = depth - 1;
			return kickUserData;
		}
	}
}
