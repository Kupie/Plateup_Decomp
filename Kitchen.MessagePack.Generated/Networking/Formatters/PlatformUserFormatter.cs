using System;
using MessagePack;
using MessagePack.Formatters;
using Platforms;

namespace Networking.Formatters
{
	// Token: 0x0200011A RID: 282
	[MessagePackFormatter(typeof(PlatformUser))]
	public class PlatformUserFormatter : IMessagePackFormatter<PlatformUser>, IMessagePackFormatter
	{
		// Token: 0x06000346 RID: 838 RVA: 0x00016033 File Offset: 0x00014233
		public void Serialize(ref MessagePackWriter writer, PlatformUser value, MessagePackSerializerOptions options)
		{
			writer.WriteArrayHeader(2);
			writer.WriteInt32(0);
			writer.Write("");
		}

		// Token: 0x06000347 RID: 839 RVA: 0x00016050 File Offset: 0x00014250
		public PlatformUser Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			reader.Skip();
			return default(PlatformUser);
		}

		// Token: 0x04000018 RID: 24
		public static readonly PlatformUserFormatter Instance = new PlatformUserFormatter();
	}
}
