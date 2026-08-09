using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x020000D9 RID: 217
	public sealed class StartDayWarningView_ResponseDataFormatter : IMessagePackFormatter<StartDayWarningView.ResponseData>, IMessagePackFormatter
	{
		// Token: 0x06000282 RID: 642 RVA: 0x0001392A File Offset: 0x00011B2A
		public void Serialize(ref MessagePackWriter writer, StartDayWarningView.ResponseData value, MessagePackSerializerOptions options)
		{
			writer.WriteArrayHeader(1);
			writer.Write(value.IsComplete);
		}

		// Token: 0x06000283 RID: 643 RVA: 0x00013940 File Offset: 0x00011B40
		public StartDayWarningView.ResponseData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			int num = reader.ReadArrayHeader();
			StartDayWarningView.ResponseData responseData = default(StartDayWarningView.ResponseData);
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
