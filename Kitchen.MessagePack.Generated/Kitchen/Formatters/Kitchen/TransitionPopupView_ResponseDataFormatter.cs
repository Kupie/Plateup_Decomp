using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x020000E1 RID: 225
	public sealed class TransitionPopupView_ResponseDataFormatter : IMessagePackFormatter<TransitionPopupView.ResponseData>, IMessagePackFormatter
	{
		// Token: 0x0600029A RID: 666 RVA: 0x000140E3 File Offset: 0x000122E3
		public void Serialize(ref MessagePackWriter writer, TransitionPopupView.ResponseData value, MessagePackSerializerOptions options)
		{
			writer.WriteArrayHeader(1);
			writer.Write(value.IsComplete);
		}

		// Token: 0x0600029B RID: 667 RVA: 0x000140FC File Offset: 0x000122FC
		public TransitionPopupView.ResponseData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			int num = reader.ReadArrayHeader();
			TransitionPopupView.ResponseData responseData = default(TransitionPopupView.ResponseData);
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
