using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x020000E5 RID: 229
	public sealed class UnlockRewardTypeFormatter : IMessagePackFormatter<UnlockRewardType>, IMessagePackFormatter
	{
		// Token: 0x060002A6 RID: 678 RVA: 0x000143C3 File Offset: 0x000125C3
		public void Serialize(ref MessagePackWriter writer, UnlockRewardType value, MessagePackSerializerOptions options)
		{
			writer.Write((int)value);
		}

		// Token: 0x060002A7 RID: 679 RVA: 0x000143CC File Offset: 0x000125CC
		public UnlockRewardType Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			return (UnlockRewardType)reader.ReadInt32();
		}
	}
}
