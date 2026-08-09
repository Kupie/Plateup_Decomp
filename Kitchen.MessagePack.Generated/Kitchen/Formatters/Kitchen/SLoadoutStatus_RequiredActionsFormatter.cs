using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x020000C0 RID: 192
	public sealed class SLoadoutStatus_RequiredActionsFormatter : IMessagePackFormatter<SLoadoutStatus.RequiredActions>, IMessagePackFormatter
	{
		// Token: 0x06000237 RID: 567 RVA: 0x000127E8 File Offset: 0x000109E8
		public void Serialize(ref MessagePackWriter writer, SLoadoutStatus.RequiredActions value, MessagePackSerializerOptions options)
		{
			writer.Write((int)value);
		}

		// Token: 0x06000238 RID: 568 RVA: 0x000127F1 File Offset: 0x000109F1
		public SLoadoutStatus.RequiredActions Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			return (SLoadoutStatus.RequiredActions)reader.ReadInt32();
		}
	}
}
