using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x0200004F RID: 79
	public sealed class EndgamePopupView_ResponseDataFormatter : IMessagePackFormatter<EndgamePopupView.ResponseData>, IMessagePackFormatter
	{
		// Token: 0x060000E4 RID: 228 RVA: 0x000080A5 File Offset: 0x000062A5
		public void Serialize(ref MessagePackWriter writer, EndgamePopupView.ResponseData value, MessagePackSerializerOptions options)
		{
			writer.WriteArrayHeader(1);
			writer.Write(value.IsComplete);
		}

		// Token: 0x060000E5 RID: 229 RVA: 0x000080BC File Offset: 0x000062BC
		public EndgamePopupView.ResponseData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			int num = reader.ReadArrayHeader();
			EndgamePopupView.ResponseData responseData = default(EndgamePopupView.ResponseData);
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
