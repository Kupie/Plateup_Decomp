using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x02000081 RID: 129
	public sealed class KickReasonFormatter : IMessagePackFormatter<KickReason>, IMessagePackFormatter
	{
		// Token: 0x0600017A RID: 378 RVA: 0x0000F289 File Offset: 0x0000D489
		public void Serialize(ref MessagePackWriter writer, KickReason value, MessagePackSerializerOptions options)
		{
			writer.Write((int)value);
		}

		// Token: 0x0600017B RID: 379 RVA: 0x0000F292 File Offset: 0x0000D492
		public KickReason Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			return (KickReason)reader.ReadInt32();
		}
	}
}
