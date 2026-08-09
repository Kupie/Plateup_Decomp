using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x020000E7 RID: 231
	public sealed class UnlockSelectPopupView_ChoiceFormatter : IMessagePackFormatter<UnlockSelectPopupView.Choice>, IMessagePackFormatter
	{
		// Token: 0x060002AC RID: 684 RVA: 0x000143F5 File Offset: 0x000125F5
		public void Serialize(ref MessagePackWriter writer, UnlockSelectPopupView.Choice value, MessagePackSerializerOptions options)
		{
			writer.Write((int)value);
		}

		// Token: 0x060002AD RID: 685 RVA: 0x000143FE File Offset: 0x000125FE
		public UnlockSelectPopupView.Choice Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			return (UnlockSelectPopupView.Choice)reader.ReadInt32();
		}
	}
}
