using System;
using MessagePack;
using MessagePack.Formatters;
using Platforms;

namespace Kitchen.Formatters.Platforms
{
	// Token: 0x02000007 RID: 7
	public sealed class PlatformTypeFormatter : IMessagePackFormatter<PlatformType>, IMessagePackFormatter
	{
		// Token: 0x0600000C RID: 12 RVA: 0x00004434 File Offset: 0x00002634
		public void Serialize(ref MessagePackWriter writer, PlatformType value, MessagePackSerializerOptions options)
		{
			writer.Write((int)value);
		}

		// Token: 0x0600000D RID: 13 RVA: 0x0000443D File Offset: 0x0000263D
		public PlatformType Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			return (PlatformType)reader.ReadInt32();
		}
	}
}
