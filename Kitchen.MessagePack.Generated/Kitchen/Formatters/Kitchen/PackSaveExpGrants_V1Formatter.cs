using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x0200009E RID: 158
	public sealed class PackSaveExpGrants_V1Formatter : IMessagePackFormatter<PackSaveExpGrants.V1>, IMessagePackFormatter
	{
		// Token: 0x060001D1 RID: 465 RVA: 0x00010A1C File Offset: 0x0000EC1C
		public void Serialize(ref MessagePackWriter writer, PackSaveExpGrants.V1 value, MessagePackSerializerOptions options)
		{
			writer.WriteArrayHeader(3);
			writer.Write(value.Amount);
			writer.Write(value.ExpIdentifier);
			writer.Write(value.IsGranted);
		}

		// Token: 0x060001D2 RID: 466 RVA: 0x00010A4C File Offset: 0x0000EC4C
		public PackSaveExpGrants.V1 Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			int num = reader.ReadArrayHeader();
			PackSaveExpGrants.V1 v = default(PackSaveExpGrants.V1);
			for (int i = 0; i < num; i++)
			{
				switch (i)
				{
				case 0:
					v.Amount = reader.ReadInt32();
					break;
				case 1:
					v.ExpIdentifier = reader.ReadInt32();
					break;
				case 2:
					v.IsGranted = reader.ReadBoolean();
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
