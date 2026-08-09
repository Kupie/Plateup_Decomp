using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x020000C8 RID: 200
	public sealed class SceneTypeFormatter : IMessagePackFormatter<SceneType>, IMessagePackFormatter
	{
		// Token: 0x0600024F RID: 591 RVA: 0x00012D26 File Offset: 0x00010F26
		public void Serialize(ref MessagePackWriter writer, SceneType value, MessagePackSerializerOptions options)
		{
			writer.Write((int)value);
		}

		// Token: 0x06000250 RID: 592 RVA: 0x00012D2F File Offset: 0x00010F2F
		public SceneType Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			return (SceneType)reader.ReadInt32();
		}
	}
}
