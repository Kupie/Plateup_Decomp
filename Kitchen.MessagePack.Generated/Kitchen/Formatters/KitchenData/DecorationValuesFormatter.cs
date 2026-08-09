using System;
using KitchenData;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.KitchenData
{
	// Token: 0x02000103 RID: 259
	public sealed class DecorationValuesFormatter : IMessagePackFormatter<DecorationValues>, IMessagePackFormatter
	{
		// Token: 0x06000300 RID: 768 RVA: 0x00015450 File Offset: 0x00013650
		public void Serialize(ref MessagePackWriter writer, DecorationValues value, MessagePackSerializerOptions options)
		{
			writer.WriteArrayHeader(5);
			writer.Write(value.Exclusive);
			writer.Write(value.Affordable);
			writer.Write(value.Charming);
			writer.Write(value.Formal);
			writer.Write(value.Kitchen);
		}

		// Token: 0x06000301 RID: 769 RVA: 0x000154A0 File Offset: 0x000136A0
		public DecorationValues Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			int num = reader.ReadArrayHeader();
			DecorationValues decorationValues = default(DecorationValues);
			for (int i = 0; i < num; i++)
			{
				switch (i)
				{
				case 0:
					decorationValues.Exclusive = reader.ReadInt32();
					break;
				case 1:
					decorationValues.Affordable = reader.ReadInt32();
					break;
				case 2:
					decorationValues.Charming = reader.ReadInt32();
					break;
				case 3:
					decorationValues.Formal = reader.ReadInt32();
					break;
				case 4:
					decorationValues.Kitchen = reader.ReadInt32();
					break;
				default:
					reader.Skip();
					break;
				}
			}
			int depth = reader.Depth;
			reader.Depth = depth - 1;
			return decorationValues;
		}
	}
}
