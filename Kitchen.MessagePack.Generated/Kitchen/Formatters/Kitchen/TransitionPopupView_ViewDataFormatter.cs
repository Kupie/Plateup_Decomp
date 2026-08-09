using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x020000E2 RID: 226
	public sealed class TransitionPopupView_ViewDataFormatter : IMessagePackFormatter<TransitionPopupView.ViewData>, IMessagePackFormatter
	{
		// Token: 0x0600029D RID: 669 RVA: 0x00014174 File Offset: 0x00012374
		public void Serialize(ref MessagePackWriter writer, TransitionPopupView.ViewData value, MessagePackSerializerOptions options)
		{
			writer.WriteArrayHeader(0);
		}

		// Token: 0x0600029E RID: 670 RVA: 0x00014180 File Offset: 0x00012380
		public TransitionPopupView.ViewData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			reader.Skip();
			return default(TransitionPopupView.ViewData);
		}
	}
}
