using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x020000B0 RID: 176
	public sealed class PlayerOutfitFormatter : IMessagePackFormatter<PlayerOutfit>, IMessagePackFormatter
	{
		// Token: 0x06000207 RID: 519 RVA: 0x00011B41 File Offset: 0x0000FD41
		public void Serialize(ref MessagePackWriter writer, PlayerOutfit value, MessagePackSerializerOptions options)
		{
			writer.Write((int)value);
		}

		// Token: 0x06000208 RID: 520 RVA: 0x00011B4A File Offset: 0x0000FD4A
		public PlayerOutfit Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			return (PlayerOutfit)reader.ReadInt32();
		}
	}
}
