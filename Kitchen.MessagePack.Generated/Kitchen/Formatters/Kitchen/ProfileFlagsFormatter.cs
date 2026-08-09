using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x020000B8 RID: 184
	public sealed class ProfileFlagsFormatter : IMessagePackFormatter<ProfileFlags>, IMessagePackFormatter
	{
		// Token: 0x0600021F RID: 543 RVA: 0x000121D8 File Offset: 0x000103D8
		public void Serialize(ref MessagePackWriter writer, ProfileFlags value, MessagePackSerializerOptions options)
		{
			writer.Write((int)value);
		}

		// Token: 0x06000220 RID: 544 RVA: 0x000121E1 File Offset: 0x000103E1
		public ProfileFlags Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			return (ProfileFlags)reader.ReadInt32();
		}
	}
}
