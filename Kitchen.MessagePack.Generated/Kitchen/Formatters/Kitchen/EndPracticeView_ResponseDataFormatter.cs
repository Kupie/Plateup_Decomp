using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x0200004D RID: 77
	public sealed class EndPracticeView_ResponseDataFormatter : IMessagePackFormatter<EndPracticeView.ResponseData>, IMessagePackFormatter
	{
		// Token: 0x060000DE RID: 222 RVA: 0x00007F47 File Offset: 0x00006147
		public void Serialize(ref MessagePackWriter writer, EndPracticeView.ResponseData value, MessagePackSerializerOptions options)
		{
			writer.WriteArrayHeader(1);
			writer.Write(value.IsComplete);
		}

		// Token: 0x060000DF RID: 223 RVA: 0x00007F60 File Offset: 0x00006160
		public EndPracticeView.ResponseData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			int num = reader.ReadArrayHeader();
			EndPracticeView.ResponseData responseData = default(EndPracticeView.ResponseData);
			for (int i = 0; i < num; i++)
			{
				if (i == 0)
				{
					responseData.IsComplete = reader.ReadBoolean();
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
