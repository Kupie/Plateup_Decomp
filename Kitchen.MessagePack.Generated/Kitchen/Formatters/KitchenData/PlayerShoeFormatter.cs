using System;
using KitchenData;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.KitchenData
{
	// Token: 0x02000108 RID: 264
	public sealed class PlayerShoeFormatter : IMessagePackFormatter<PlayerShoe>, IMessagePackFormatter
	{
		// Token: 0x0600030F RID: 783 RVA: 0x00015648 File Offset: 0x00013848
		public void Serialize(ref MessagePackWriter writer, PlayerShoe value, MessagePackSerializerOptions options)
		{
			writer.Write((int)value);
		}

		// Token: 0x06000310 RID: 784 RVA: 0x00015651 File Offset: 0x00013851
		public PlayerShoe Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			return (PlayerShoe)reader.ReadInt32();
		}
	}
}
