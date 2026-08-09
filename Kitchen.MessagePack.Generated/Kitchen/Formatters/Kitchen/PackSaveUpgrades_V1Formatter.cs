using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x020000A4 RID: 164
	public sealed class PackSaveUpgrades_V1Formatter : IMessagePackFormatter<PackSaveUpgrades.V1>, IMessagePackFormatter
	{
		// Token: 0x060001E3 RID: 483 RVA: 0x00010F8C File Offset: 0x0000F18C
		public void Serialize(ref MessagePackWriter writer, PackSaveUpgrades.V1 value, MessagePackSerializerOptions options)
		{
			IFormatterResolver resolver = options.Resolver;
			writer.WriteArrayHeader(4);
			writer.Write(value.ID);
			writer.Write(value.IsFromLevel);
			resolver.GetFormatterWithVerify<SerializableVector3>().Serialize(ref writer, value.Location, options);
			writer.Write(value.HasLocation);
		}

		// Token: 0x060001E4 RID: 484 RVA: 0x00010FDC File Offset: 0x0000F1DC
		public PackSaveUpgrades.V1 Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			IFormatterResolver resolver = options.Resolver;
			int num = reader.ReadArrayHeader();
			PackSaveUpgrades.V1 v = default(PackSaveUpgrades.V1);
			for (int i = 0; i < num; i++)
			{
				switch (i)
				{
				case 0:
					v.ID = reader.ReadInt32();
					break;
				case 1:
					v.IsFromLevel = reader.ReadBoolean();
					break;
				case 2:
					v.Location = resolver.GetFormatterWithVerify<SerializableVector3>().Deserialize(ref reader, options);
					break;
				case 3:
					v.HasLocation = reader.ReadBoolean();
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
