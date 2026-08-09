using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x020000A3 RID: 163
	public sealed class PackSaveSpeedrun_V1Formatter : IMessagePackFormatter<PackSaveSpeedrun.V1>, IMessagePackFormatter
	{
		// Token: 0x060001E0 RID: 480 RVA: 0x00010E97 File Offset: 0x0000F097
		public void Serialize(ref MessagePackWriter writer, PackSaveSpeedrun.V1 value, MessagePackSerializerOptions options)
		{
			writer.WriteArrayHeader(4);
			writer.Write(value.Year);
			writer.Write(value.Week);
			writer.Write(value.DurationMilliseconds);
			writer.Write(value.Percentile);
		}

		// Token: 0x060001E1 RID: 481 RVA: 0x00010ED0 File Offset: 0x0000F0D0
		public PackSaveSpeedrun.V1 Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			int num = reader.ReadArrayHeader();
			PackSaveSpeedrun.V1 v = default(PackSaveSpeedrun.V1);
			for (int i = 0; i < num; i++)
			{
				switch (i)
				{
				case 0:
					v.Year = reader.ReadInt32();
					break;
				case 1:
					v.Week = reader.ReadInt32();
					break;
				case 2:
					v.DurationMilliseconds = reader.ReadInt32();
					break;
				case 3:
					v.Percentile = reader.ReadSingle();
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
