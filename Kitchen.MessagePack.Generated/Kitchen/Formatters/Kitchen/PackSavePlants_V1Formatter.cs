using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x020000A2 RID: 162
	public sealed class PackSavePlants_V1Formatter : IMessagePackFormatter<PackSavePlants.V1>, IMessagePackFormatter
	{
		// Token: 0x060001DD RID: 477 RVA: 0x00010D20 File Offset: 0x0000EF20
		public void Serialize(ref MessagePackWriter writer, PackSavePlants.V1 value, MessagePackSerializerOptions options)
		{
			IFormatterResolver resolver = options.Resolver;
			writer.WriteArrayHeader(5);
			resolver.GetFormatterWithVerify<Optional<CUpgrade>>().Serialize(ref writer, value.Upgrade, options);
			resolver.GetFormatterWithVerify<Optional<CPersistentItemSlot>>().Serialize(ref writer, value.Slot, options);
			resolver.GetFormatterWithVerify<Optional<CModifiers>>().Serialize(ref writer, value.Modifiers, options);
			resolver.GetFormatterWithVerify<Optional<CSeedling>>().Serialize(ref writer, value.Seedling, options);
			resolver.GetFormatterWithVerify<Optional<CPlant>>().Serialize(ref writer, value.Plant, options);
		}

		// Token: 0x060001DE RID: 478 RVA: 0x00010D98 File Offset: 0x0000EF98
		public PackSavePlants.V1 Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			IFormatterResolver resolver = options.Resolver;
			int num = reader.ReadArrayHeader();
			PackSavePlants.V1 v = default(PackSavePlants.V1);
			for (int i = 0; i < num; i++)
			{
				switch (i)
				{
				case 0:
					v.Upgrade = resolver.GetFormatterWithVerify<Optional<CUpgrade>>().Deserialize(ref reader, options);
					break;
				case 1:
					v.Slot = resolver.GetFormatterWithVerify<Optional<CPersistentItemSlot>>().Deserialize(ref reader, options);
					break;
				case 2:
					v.Modifiers = resolver.GetFormatterWithVerify<Optional<CModifiers>>().Deserialize(ref reader, options);
					break;
				case 3:
					v.Seedling = resolver.GetFormatterWithVerify<Optional<CSeedling>>().Deserialize(ref reader, options);
					break;
				case 4:
					v.Plant = resolver.GetFormatterWithVerify<Optional<CPlant>>().Deserialize(ref reader, options);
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
