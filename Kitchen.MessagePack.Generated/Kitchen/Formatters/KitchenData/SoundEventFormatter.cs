using System;
using KitchenData;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.KitchenData
{
	// Token: 0x0200010A RID: 266
	public sealed class SoundEventFormatter : IMessagePackFormatter<SoundEvent>, IMessagePackFormatter
	{
		// Token: 0x06000315 RID: 789 RVA: 0x0001567A File Offset: 0x0001387A
		public void Serialize(ref MessagePackWriter writer, SoundEvent value, MessagePackSerializerOptions options)
		{
			writer.Write((int)value);
		}

		// Token: 0x06000316 RID: 790 RVA: 0x00015683 File Offset: 0x00013883
		public SoundEvent Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			return (SoundEvent)reader.ReadInt32();
		}
	}
}
