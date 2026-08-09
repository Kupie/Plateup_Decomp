using System;
using KitchenData;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.KitchenData
{
	// Token: 0x02000109 RID: 265
	public sealed class PopupTypeFormatter : IMessagePackFormatter<PopupType>, IMessagePackFormatter
	{
		// Token: 0x06000312 RID: 786 RVA: 0x00015661 File Offset: 0x00013861
		public void Serialize(ref MessagePackWriter writer, PopupType value, MessagePackSerializerOptions options)
		{
			writer.Write((int)value);
		}

		// Token: 0x06000313 RID: 787 RVA: 0x0001566A File Offset: 0x0001386A
		public PopupType Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			return (PopupType)reader.ReadInt32();
		}
	}
}
