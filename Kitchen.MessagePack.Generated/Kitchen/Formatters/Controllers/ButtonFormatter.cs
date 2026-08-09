using System;
using Controllers;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Controllers
{
	// Token: 0x0200010F RID: 271
	public sealed class ButtonFormatter : IMessagePackFormatter<Button>, IMessagePackFormatter
	{
		// Token: 0x06000324 RID: 804 RVA: 0x000158E8 File Offset: 0x00013AE8
		public void Serialize(ref MessagePackWriter writer, Button value, MessagePackSerializerOptions options)
		{
			writer.Write((int)value);
		}

		// Token: 0x06000325 RID: 805 RVA: 0x000158F1 File Offset: 0x00013AF1
		public Button Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			return (Button)reader.ReadInt32();
		}
	}
}
