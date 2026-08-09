using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x02000076 RID: 118
	public sealed class InputIndicatorMessageFormatter : IMessagePackFormatter<InputIndicatorMessage>, IMessagePackFormatter
	{
		// Token: 0x06000159 RID: 345 RVA: 0x0000E860 File Offset: 0x0000CA60
		public void Serialize(ref MessagePackWriter writer, InputIndicatorMessage value, MessagePackSerializerOptions options)
		{
			writer.Write((int)value);
		}

		// Token: 0x0600015A RID: 346 RVA: 0x0000E869 File Offset: 0x0000CA69
		public InputIndicatorMessage Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			return (InputIndicatorMessage)reader.ReadInt32();
		}
	}
}
