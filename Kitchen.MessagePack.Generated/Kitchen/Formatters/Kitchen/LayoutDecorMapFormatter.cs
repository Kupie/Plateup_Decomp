using System;
using MessagePack;
using MessagePack.Formatters;
using Unity.Collections;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x02000084 RID: 132
	public sealed class LayoutDecorMapFormatter : IMessagePackFormatter<LayoutDecorMap>, IMessagePackFormatter
	{
		// Token: 0x06000183 RID: 387 RVA: 0x0000F4B0 File Offset: 0x0000D6B0
		public void Serialize(ref MessagePackWriter writer, LayoutDecorMap value, MessagePackSerializerOptions options)
		{
			IFormatterResolver resolver = options.Resolver;
			writer.WriteArrayHeader(3);
			resolver.GetFormatterWithVerify<FixedListInt64>().Serialize(ref writer, value.Rooms, options);
			resolver.GetFormatterWithVerify<FixedListInt64>().Serialize(ref writer, value.Wallpapers, options);
			resolver.GetFormatterWithVerify<FixedListInt64>().Serialize(ref writer, value.Floors, options);
		}

		// Token: 0x06000184 RID: 388 RVA: 0x0000F504 File Offset: 0x0000D704
		public LayoutDecorMap Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			IFormatterResolver resolver = options.Resolver;
			int num = reader.ReadArrayHeader();
			LayoutDecorMap layoutDecorMap = default(LayoutDecorMap);
			for (int i = 0; i < num; i++)
			{
				switch (i)
				{
				case 0:
					layoutDecorMap.Rooms = resolver.GetFormatterWithVerify<FixedListInt64>().Deserialize(ref reader, options);
					break;
				case 1:
					layoutDecorMap.Wallpapers = resolver.GetFormatterWithVerify<FixedListInt64>().Deserialize(ref reader, options);
					break;
				case 2:
					layoutDecorMap.Floors = resolver.GetFormatterWithVerify<FixedListInt64>().Deserialize(ref reader, options);
					break;
				default:
					reader.Skip();
					break;
				}
			}
			int depth = reader.Depth;
			reader.Depth = depth - 1;
			return layoutDecorMap;
		}
	}
}
