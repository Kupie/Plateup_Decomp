using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x020000DC RID: 220
	public sealed class StartPracticePopup_CRequestFormatter : IMessagePackFormatter<StartPracticePopup.CRequest>, IMessagePackFormatter
	{
		// Token: 0x0600028B RID: 651 RVA: 0x00013BEC File Offset: 0x00011DEC
		public void Serialize(ref MessagePackWriter writer, StartPracticePopup.CRequest value, MessagePackSerializerOptions options)
		{
			writer.WriteArrayHeader(0);
		}

		// Token: 0x0600028C RID: 652 RVA: 0x00013BF8 File Offset: 0x00011DF8
		public StartPracticePopup.CRequest Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			reader.Skip();
			return default(StartPracticePopup.CRequest);
		}
	}
}
