using System;
using KitchenData;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x02000025 RID: 37
	public sealed class CPlantFormatter : IMessagePackFormatter<CPlant>, IMessagePackFormatter
	{
		// Token: 0x06000066 RID: 102 RVA: 0x00005D38 File Offset: 0x00003F38
		public void Serialize(ref MessagePackWriter writer, CPlant value, MessagePackSerializerOptions options)
		{
			IFormatterResolver resolver = options.Resolver;
			writer.WriteArrayHeader(1);
			resolver.GetFormatterWithVerify<PlantStrength>().Serialize(ref writer, value.Strength, options);
		}

		// Token: 0x06000067 RID: 103 RVA: 0x00005D5C File Offset: 0x00003F5C
		public CPlant Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			IFormatterResolver resolver = options.Resolver;
			int num = reader.ReadArrayHeader();
			CPlant cplant = default(CPlant);
			for (int i = 0; i < num; i++)
			{
				if (i == 0)
				{
					cplant.Strength = resolver.GetFormatterWithVerify<PlantStrength>().Deserialize(ref reader, options);
				}
				else
				{
					reader.Skip();
				}
			}
			int depth = reader.Depth;
			reader.Depth = depth - 1;
			return cplant;
		}
	}
}
