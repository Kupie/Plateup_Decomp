using System;
using KitchenData;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.KitchenData
{
	// Token: 0x02000105 RID: 261
	public sealed class NewsItemTypeFormatter : IMessagePackFormatter<NewsItemType>, IMessagePackFormatter
	{
		// Token: 0x06000306 RID: 774 RVA: 0x00015586 File Offset: 0x00013786
		public void Serialize(ref MessagePackWriter writer, NewsItemType value, MessagePackSerializerOptions options)
		{
			writer.Write((int)value);
		}

		// Token: 0x06000307 RID: 775 RVA: 0x0001558F File Offset: 0x0001378F
		public NewsItemType Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			return (NewsItemType)reader.ReadInt32();
		}
	}
}
