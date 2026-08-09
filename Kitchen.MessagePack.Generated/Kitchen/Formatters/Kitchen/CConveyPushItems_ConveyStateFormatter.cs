using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x0200001B RID: 27
	public sealed class CConveyPushItems_ConveyStateFormatter : IMessagePackFormatter<CConveyPushItems.ConveyState>, IMessagePackFormatter
	{
		// Token: 0x06000048 RID: 72 RVA: 0x000054FF File Offset: 0x000036FF
		public void Serialize(ref MessagePackWriter writer, CConveyPushItems.ConveyState value, MessagePackSerializerOptions options)
		{
			writer.Write((int)value);
		}

		// Token: 0x06000049 RID: 73 RVA: 0x00005508 File Offset: 0x00003708
		public CConveyPushItems.ConveyState Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			return (CConveyPushItems.ConveyState)reader.ReadInt32();
		}
	}
}
