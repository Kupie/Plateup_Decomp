using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x0200002C RID: 44
	public sealed class CUpgradeFormatter : IMessagePackFormatter<CUpgrade>, IMessagePackFormatter
	{
		// Token: 0x0600007B RID: 123 RVA: 0x00006209 File Offset: 0x00004409
		public void Serialize(ref MessagePackWriter writer, CUpgrade value, MessagePackSerializerOptions options)
		{
			writer.WriteArrayHeader(2);
			writer.Write(value.ID);
			writer.Write(value.IsFromLevel);
		}

		// Token: 0x0600007C RID: 124 RVA: 0x0000622C File Offset: 0x0000442C
		public CUpgrade Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			int num = reader.ReadArrayHeader();
			CUpgrade cupgrade = default(CUpgrade);
			for (int i = 0; i < num; i++)
			{
				if (i != 0)
				{
					if (i != 1)
					{
						reader.Skip();
					}
					else
					{
						cupgrade.IsFromLevel = reader.ReadBoolean();
					}
				}
				else
				{
					cupgrade.ID = reader.ReadInt32();
				}
			}
			int depth = reader.Depth;
			reader.Depth = depth - 1;
			return cupgrade;
		}
	}
}
