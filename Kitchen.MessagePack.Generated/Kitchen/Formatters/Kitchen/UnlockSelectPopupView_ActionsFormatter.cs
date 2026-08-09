using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x020000E6 RID: 230
	public sealed class UnlockSelectPopupView_ActionsFormatter : IMessagePackFormatter<UnlockSelectPopupView.Actions>, IMessagePackFormatter
	{
		// Token: 0x060002A9 RID: 681 RVA: 0x000143DC File Offset: 0x000125DC
		public void Serialize(ref MessagePackWriter writer, UnlockSelectPopupView.Actions value, MessagePackSerializerOptions options)
		{
			writer.Write((int)value);
		}

		// Token: 0x060002AA RID: 682 RVA: 0x000143E5 File Offset: 0x000125E5
		public UnlockSelectPopupView.Actions Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			return (UnlockSelectPopupView.Actions)reader.ReadInt32();
		}
	}
}
