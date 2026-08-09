using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x02000085 RID: 133
	public sealed class LayoutDecorView_DecorationUpdatesFormatter : IMessagePackFormatter<LayoutDecorView.DecorationUpdates>, IMessagePackFormatter
	{
		// Token: 0x06000186 RID: 390 RVA: 0x0000F5C9 File Offset: 0x0000D7C9
		public void Serialize(ref MessagePackWriter writer, LayoutDecorView.DecorationUpdates value, MessagePackSerializerOptions options)
		{
			IFormatterResolver resolver = options.Resolver;
			writer.WriteArrayHeader(1);
			resolver.GetFormatterWithVerify<LayoutDecorMap>().Serialize(ref writer, value.Map, options);
		}

		// Token: 0x06000187 RID: 391 RVA: 0x0000F5EC File Offset: 0x0000D7EC
		public LayoutDecorView.DecorationUpdates Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			IFormatterResolver resolver = options.Resolver;
			int num = reader.ReadArrayHeader();
			LayoutDecorView.DecorationUpdates decorationUpdates = default(LayoutDecorView.DecorationUpdates);
			for (int i = 0; i < num; i++)
			{
				if (i == 0)
				{
					decorationUpdates.Map = resolver.GetFormatterWithVerify<LayoutDecorMap>().Deserialize(ref reader, options);
				}
				else
				{
					reader.Skip();
				}
			}
			int depth = reader.Depth;
			reader.Depth = depth - 1;
			return decorationUpdates;
		}
	}
}
