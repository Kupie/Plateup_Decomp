using System;
using KitchenData;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.KitchenData
{
	// Token: 0x02000102 RID: 258
	public sealed class DecorationTypeFormatter : IMessagePackFormatter<DecorationType>, IMessagePackFormatter
	{
		// Token: 0x060002FD RID: 765 RVA: 0x00015437 File Offset: 0x00013637
		public void Serialize(ref MessagePackWriter writer, DecorationType value, MessagePackSerializerOptions options)
		{
			writer.Write((int)value);
		}

		// Token: 0x060002FE RID: 766 RVA: 0x00015440 File Offset: 0x00013640
		public DecorationType Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			return (DecorationType)reader.ReadInt32();
		}
	}
}
