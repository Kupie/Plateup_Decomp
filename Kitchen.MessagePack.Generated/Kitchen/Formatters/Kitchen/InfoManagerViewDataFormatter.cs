using System;
using System.Collections.Generic;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x02000075 RID: 117
	public sealed class InfoManagerViewDataFormatter : IMessagePackFormatter<InfoManagerViewData>, IMessagePackFormatter
	{
		// Token: 0x06000156 RID: 342 RVA: 0x0000E785 File Offset: 0x0000C985
		public void Serialize(ref MessagePackWriter writer, InfoManagerViewData value, MessagePackSerializerOptions options)
		{
			IFormatterResolver resolver = options.Resolver;
			writer.WriteArrayHeader(2);
			resolver.GetFormatterWithVerify<List<InfoManagerPlayerDetail>>().Serialize(ref writer, value.Players, options);
			resolver.GetFormatterWithVerify<List<InfoManagerPeerDetail>>().Serialize(ref writer, value.Peers, options);
		}

		// Token: 0x06000157 RID: 343 RVA: 0x0000E7BC File Offset: 0x0000C9BC
		public InfoManagerViewData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			IFormatterResolver resolver = options.Resolver;
			int num = reader.ReadArrayHeader();
			InfoManagerViewData infoManagerViewData = default(InfoManagerViewData);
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
						infoManagerViewData.Peers = resolver.GetFormatterWithVerify<List<InfoManagerPeerDetail>>().Deserialize(ref reader, options);
					}
				}
				else
				{
					infoManagerViewData.Players = resolver.GetFormatterWithVerify<List<InfoManagerPlayerDetail>>().Deserialize(ref reader, options);
				}
			}
			int depth = reader.Depth;
			reader.Depth = depth - 1;
			return infoManagerViewData;
		}
	}
}
