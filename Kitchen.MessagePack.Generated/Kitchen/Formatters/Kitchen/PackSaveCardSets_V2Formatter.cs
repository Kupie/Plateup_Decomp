using System;
using System.Collections.Generic;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x0200009B RID: 155
	public sealed class PackSaveCardSets_V2Formatter : IMessagePackFormatter<PackSaveCardSets.V2>, IMessagePackFormatter
	{
		// Token: 0x060001C8 RID: 456 RVA: 0x00010728 File Offset: 0x0000E928
		public void Serialize(ref MessagePackWriter writer, PackSaveCardSets.V2 value, MessagePackSerializerOptions options)
		{
			IFormatterResolver resolver = options.Resolver;
			writer.WriteArrayHeader(4);
			writer.Write(value.Tier);
			resolver.GetFormatterWithVerify<string>().Serialize(ref writer, value.Name, options);
			resolver.GetFormatterWithVerify<List<int>>().Serialize(ref writer, value.Cards, options);
			writer.Write(value.MapSeed);
		}

		// Token: 0x060001C9 RID: 457 RVA: 0x00010780 File Offset: 0x0000E980
		public PackSaveCardSets.V2 Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			IFormatterResolver resolver = options.Resolver;
			int num = reader.ReadArrayHeader();
			PackSaveCardSets.V2 v = default(PackSaveCardSets.V2);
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
				case 3:
					v.MapSeed = reader.ReadInt32();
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
