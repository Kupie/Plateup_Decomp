using System;
using KitchenData;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x0200009C RID: 156
	public sealed class PackSaveCardSets_V4Formatter : IMessagePackFormatter<PackSaveCardSets.V4>, IMessagePackFormatter
	{
		// Token: 0x060001CB RID: 459 RVA: 0x00010854 File Offset: 0x0000EA54
		public void Serialize(ref MessagePackWriter writer, PackSaveCardSets.V4 value, MessagePackSerializerOptions options)
		{
			IFormatterResolver resolver = options.Resolver;
			writer.WriteArrayHeader(4);
			writer.Write(value.Tier);
			resolver.GetFormatterWithVerify<string>().Serialize(ref writer, value.Name, options);
			resolver.GetFormatterWithVerify<DataObjectList>().Serialize(ref writer, value.Cards, options);
			resolver.GetFormatterWithVerify<Seed>().Serialize(ref writer, value.MapSeed, options);
		}

		// Token: 0x060001CC RID: 460 RVA: 0x000108B4 File Offset: 0x0000EAB4
		public PackSaveCardSets.V4 Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			IFormatterResolver resolver = options.Resolver;
			int num = reader.ReadArrayHeader();
			PackSaveCardSets.V4 v = default(PackSaveCardSets.V4);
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
					v.Cards = resolver.GetFormatterWithVerify<DataObjectList>().Deserialize(ref reader, options);
					break;
				case 3:
					v.MapSeed = resolver.GetFormatterWithVerify<Seed>().Deserialize(ref reader, options);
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
