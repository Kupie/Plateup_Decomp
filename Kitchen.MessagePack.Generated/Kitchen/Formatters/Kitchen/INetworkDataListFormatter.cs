using System;
using System.Collections.Generic;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x0200006C RID: 108
	public sealed class INetworkDataListFormatter : IMessagePackFormatter<INetworkDataList>, IMessagePackFormatter
	{
		// Token: 0x0600013B RID: 315 RVA: 0x00009C96 File Offset: 0x00007E96
		public void Serialize(ref MessagePackWriter writer, INetworkDataList value, MessagePackSerializerOptions options)
		{
			if (value == null)
			{
				writer.WriteNil();
				return;
			}
			IFormatterResolver resolver = options.Resolver;
			writer.WriteArrayHeader(1);
			resolver.GetFormatterWithVerify<List<INetworkData>>().Serialize(ref writer, value.data, options);
		}

		// Token: 0x0600013C RID: 316 RVA: 0x00009CC4 File Offset: 0x00007EC4
		public INetworkDataList Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				return null;
			}
			options.Security.DepthStep(ref reader);
			IFormatterResolver resolver = options.Resolver;
			int num = reader.ReadArrayHeader();
			INetworkDataList networkDataList = new INetworkDataList();
			for (int i = 0; i < num; i++)
			{
				if (i == 0)
				{
					networkDataList.data = resolver.GetFormatterWithVerify<List<INetworkData>>().Deserialize(ref reader, options);
				}
				else
				{
					reader.Skip();
				}
			}
			int depth = reader.Depth;
			reader.Depth = depth - 1;
			return networkDataList;
		}
	}
}
