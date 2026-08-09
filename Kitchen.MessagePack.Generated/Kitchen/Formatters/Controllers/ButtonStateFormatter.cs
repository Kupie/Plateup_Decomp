using System;
using Controllers;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Controllers
{
	// Token: 0x02000110 RID: 272
	public sealed class ButtonStateFormatter : IMessagePackFormatter<ButtonState>, IMessagePackFormatter
	{
		// Token: 0x06000327 RID: 807 RVA: 0x00015901 File Offset: 0x00013B01
		public void Serialize(ref MessagePackWriter writer, ButtonState value, MessagePackSerializerOptions options)
		{
			writer.Write((int)value);
		}

		// Token: 0x06000328 RID: 808 RVA: 0x0001590A File Offset: 0x00013B0A
		public ButtonState Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			return (ButtonState)reader.ReadInt32();
		}
	}
}
