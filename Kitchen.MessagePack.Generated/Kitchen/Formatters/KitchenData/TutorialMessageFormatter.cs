using System;
using KitchenData;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.KitchenData
{
	// Token: 0x0200010B RID: 267
	public sealed class TutorialMessageFormatter : IMessagePackFormatter<TutorialMessage>, IMessagePackFormatter
	{
		// Token: 0x06000318 RID: 792 RVA: 0x00015693 File Offset: 0x00013893
		public void Serialize(ref MessagePackWriter writer, TutorialMessage value, MessagePackSerializerOptions options)
		{
			writer.Write((int)value);
		}

		// Token: 0x06000319 RID: 793 RVA: 0x0001569C File Offset: 0x0001389C
		public TutorialMessage Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			return (TutorialMessage)reader.ReadInt32();
		}
	}
}
