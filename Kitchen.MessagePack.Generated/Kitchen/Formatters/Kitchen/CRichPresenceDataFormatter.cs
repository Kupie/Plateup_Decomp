using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x0200002A RID: 42
	public sealed class CRichPresenceDataFormatter : IMessagePackFormatter<CRichPresenceData>, IMessagePackFormatter
	{
		// Token: 0x06000075 RID: 117 RVA: 0x00006065 File Offset: 0x00004265
		public void Serialize(ref MessagePackWriter writer, CRichPresenceData value, MessagePackSerializerOptions options)
		{
			writer.WriteArrayHeader(4);
			writer.Write(value.IsInGame);
			writer.Write(value.Day);
			writer.Write(value.IsMultiplayer);
			writer.Write(value.Players);
		}

		// Token: 0x06000076 RID: 118 RVA: 0x000060A0 File Offset: 0x000042A0
		public CRichPresenceData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			int num = reader.ReadArrayHeader();
			CRichPresenceData crichPresenceData = default(CRichPresenceData);
			for (int i = 0; i < num; i++)
			{
				switch (i)
				{
				case 0:
					crichPresenceData.IsInGame = reader.ReadBoolean();
					break;
				case 1:
					crichPresenceData.Day = reader.ReadInt32();
					break;
				case 2:
					crichPresenceData.IsMultiplayer = reader.ReadBoolean();
					break;
				case 3:
					crichPresenceData.Players = reader.ReadInt32();
					break;
				default:
					reader.Skip();
					break;
				}
			}
			int depth = reader.Depth;
			reader.Depth = depth - 1;
			return crichPresenceData;
		}
	}
}
