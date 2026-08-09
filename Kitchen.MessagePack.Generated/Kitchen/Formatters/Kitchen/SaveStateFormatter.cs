using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x020000C5 RID: 197
	public sealed class SaveStateFormatter : IMessagePackFormatter<SaveState>, IMessagePackFormatter
	{
		// Token: 0x06000246 RID: 582 RVA: 0x00012B01 File Offset: 0x00010D01
		public void Serialize(ref MessagePackWriter writer, SaveState value, MessagePackSerializerOptions options)
		{
			writer.Write((int)value);
		}

		// Token: 0x06000247 RID: 583 RVA: 0x00012B0A File Offset: 0x00010D0A
		public SaveState Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			return (SaveState)reader.ReadInt32();
		}
	}
}
