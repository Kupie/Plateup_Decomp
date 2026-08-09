using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x020000A6 RID: 166
	public sealed class PackSaveUpgrades_V3Formatter : IMessagePackFormatter<PackSaveUpgrades.V3>, IMessagePackFormatter
	{
		// Token: 0x060001E9 RID: 489 RVA: 0x000111C2 File Offset: 0x0000F3C2
		public void Serialize(ref MessagePackWriter writer, PackSaveUpgrades.V3 value, MessagePackSerializerOptions options)
		{
			writer.WriteArrayHeader(3);
			writer.Write(value.ID);
			writer.Write(value.IsFromLevel);
			writer.Write(value.Slot);
		}

		// Token: 0x060001EA RID: 490 RVA: 0x000111F0 File Offset: 0x0000F3F0
		public PackSaveUpgrades.V3 Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			int num = reader.ReadArrayHeader();
			PackSaveUpgrades.V3 v = default(PackSaveUpgrades.V3);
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
					v.Slot = reader.ReadInt32();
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
