using System;
using KitchenData;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.KitchenData
{
	// Token: 0x02000107 RID: 263
	public sealed class PlantStrengthFormatter : IMessagePackFormatter<PlantStrength>, IMessagePackFormatter
	{
		// Token: 0x0600030C RID: 780 RVA: 0x000155B8 File Offset: 0x000137B8
		public void Serialize(ref MessagePackWriter writer, PlantStrength value, MessagePackSerializerOptions options)
		{
			writer.WriteArrayHeader(1);
			writer.Write(value.Power);
		}

		// Token: 0x0600030D RID: 781 RVA: 0x000155D0 File Offset: 0x000137D0
		public PlantStrength Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			int num = reader.ReadArrayHeader();
			PlantStrength plantStrength = default(PlantStrength);
			for (int i = 0; i < num; i++)
			{
				if (i == 0)
				{
					plantStrength.Power = reader.ReadSingle();
				}
				else
				{
					reader.Skip();
				}
			}
			int depth = reader.Depth;
			reader.Depth = depth - 1;
			return plantStrength;
		}
	}
}
