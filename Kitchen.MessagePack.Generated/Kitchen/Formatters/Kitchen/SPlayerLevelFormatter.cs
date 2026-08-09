using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x020000C1 RID: 193
	public sealed class SPlayerLevelFormatter : IMessagePackFormatter<SPlayerLevel>, IMessagePackFormatter
	{
		// Token: 0x0600023A RID: 570 RVA: 0x00012801 File Offset: 0x00010A01
		public void Serialize(ref MessagePackWriter writer, SPlayerLevel value, MessagePackSerializerOptions options)
		{
			writer.WriteArrayHeader(2);
			writer.Write(value.Level);
			writer.Write(value.ExpProgress);
		}

		// Token: 0x0600023B RID: 571 RVA: 0x00012824 File Offset: 0x00010A24
		public SPlayerLevel Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			int num = reader.ReadArrayHeader();
			SPlayerLevel splayerLevel = default(SPlayerLevel);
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
						splayerLevel.ExpProgress = reader.ReadInt32();
					}
				}
				else
				{
					splayerLevel.Level = reader.ReadInt32();
				}
			}
			int depth = reader.Depth;
			reader.Depth = depth - 1;
			return splayerLevel;
		}
	}
}
