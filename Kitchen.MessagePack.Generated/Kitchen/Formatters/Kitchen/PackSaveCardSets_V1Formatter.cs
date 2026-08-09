using System;
using System.Collections.Generic;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x0200009A RID: 154
	public sealed class PackSaveCardSets_V1Formatter : IMessagePackFormatter<PackSaveCardSets.V1>, IMessagePackFormatter
	{
		// Token: 0x060001C5 RID: 453 RVA: 0x00010628 File Offset: 0x0000E828
		public void Serialize(ref MessagePackWriter writer, PackSaveCardSets.V1 value, MessagePackSerializerOptions options)
		{
			IFormatterResolver resolver = options.Resolver;
			writer.WriteArrayHeader(3);
			writer.Write(value.Tier);
			resolver.GetFormatterWithVerify<string>().Serialize(ref writer, value.Name, options);
			resolver.GetFormatterWithVerify<List<int>>().Serialize(ref writer, value.Cards, options);
		}

		// Token: 0x060001C6 RID: 454 RVA: 0x00010668 File Offset: 0x0000E868
		public PackSaveCardSets.V1 Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			IFormatterResolver resolver = options.Resolver;
			int num = reader.ReadArrayHeader();
			PackSaveCardSets.V1 v = default(PackSaveCardSets.V1);
			for (int i = 0; i < num; i++)
			{
				switch (i)
				{
				case 0:
					v.Tier = reader.ReadInt32();
					break;
				case 1:
					v.Name = resolver.GetFormatterWithVerify<string>().Deserialize(ref reader, options);
					break;
				case 2:
					v.Cards = resolver.GetFormatterWithVerify<List<int>>().Deserialize(ref reader, options);
					break;
				default:
					reader.Skip();
					break;
				}
			}
			int depth = reader.Depth;
			reader.Depth = depth - 1;
			return v;
		}
	}
}
