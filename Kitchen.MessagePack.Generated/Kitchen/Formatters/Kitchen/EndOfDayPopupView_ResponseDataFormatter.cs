using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x0200004B RID: 75
	public sealed class EndOfDayPopupView_ResponseDataFormatter : IMessagePackFormatter<EndOfDayPopupView.ResponseData>, IMessagePackFormatter
	{
		// Token: 0x060000D8 RID: 216 RVA: 0x00007D73 File Offset: 0x00005F73
		public void Serialize(ref MessagePackWriter writer, EndOfDayPopupView.ResponseData value, MessagePackSerializerOptions options)
		{
			writer.WriteArrayHeader(1);
			writer.Write(value.Dismiss);
		}

		// Token: 0x060000D9 RID: 217 RVA: 0x00007D88 File Offset: 0x00005F88
		public EndOfDayPopupView.ResponseData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			int num = reader.ReadArrayHeader();
			EndOfDayPopupView.ResponseData responseData = default(EndOfDayPopupView.ResponseData);
			for (int i = 0; i < num; i++)
			{
				if (i == 0)
				{
					responseData.Dismiss = reader.ReadBoolean();
				}
				else
				{
					reader.Skip();
				}
			}
			int depth = reader.Depth;
			reader.Depth = depth - 1;
			return responseData;
		}
	}
}
