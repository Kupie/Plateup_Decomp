using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x0200001C RID: 28
	public sealed class CCustomerState_StateFormatter : IMessagePackFormatter<CCustomerState.State>, IMessagePackFormatter
	{
		// Token: 0x0600004B RID: 75 RVA: 0x00005518 File Offset: 0x00003718
		public void Serialize(ref MessagePackWriter writer, CCustomerState.State value, MessagePackSerializerOptions options)
		{
			writer.Write((int)value);
		}

		// Token: 0x0600004C RID: 76 RVA: 0x00005521 File Offset: 0x00003721
		public CCustomerState.State Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			return (CCustomerState.State)reader.ReadInt32();
		}
	}
}
