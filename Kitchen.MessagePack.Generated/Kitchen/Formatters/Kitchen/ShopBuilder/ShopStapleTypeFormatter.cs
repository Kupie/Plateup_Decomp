using System;
using Kitchen.ShopBuilder;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen.ShopBuilder
{
	// Token: 0x020000F8 RID: 248
	public sealed class ShopStapleTypeFormatter : IMessagePackFormatter<ShopStapleType>, IMessagePackFormatter
	{
		// Token: 0x060002DF RID: 735 RVA: 0x00014F90 File Offset: 0x00013190
		public void Serialize(ref MessagePackWriter writer, ShopStapleType value, MessagePackSerializerOptions options)
		{
			writer.Write((int)value);
		}

		// Token: 0x060002E0 RID: 736 RVA: 0x00014F99 File Offset: 0x00013199
		public ShopStapleType Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			return (ShopStapleType)reader.ReadInt32();
		}
	}
}
