using System;
using KitchenData;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.KitchenData
{
	// Token: 0x02000106 RID: 262
	public sealed class PatienceReasonFormatter : IMessagePackFormatter<PatienceReason>, IMessagePackFormatter
	{
		// Token: 0x06000309 RID: 777 RVA: 0x0001559F File Offset: 0x0001379F
		public void Serialize(ref MessagePackWriter writer, PatienceReason value, MessagePackSerializerOptions options)
		{
			writer.Write((int)value);
		}

		// Token: 0x0600030A RID: 778 RVA: 0x000155A8 File Offset: 0x000137A8
		public PatienceReason Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			return (PatienceReason)reader.ReadInt32();
		}
	}
}
