using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x0200005F RID: 95
	public sealed class GenericPopupView_ResponseDataFormatter : IMessagePackFormatter<GenericPopupView.ResponseData>, IMessagePackFormatter
	{
		// Token: 0x06000114 RID: 276 RVA: 0x00008B68 File Offset: 0x00006D68
		public void Serialize(ref MessagePackWriter writer, GenericPopupView.ResponseData value, MessagePackSerializerOptions options)
		{
			writer.WriteArrayHeader(1);
			writer.Write(value.IsComplete);
		}

		// Token: 0x06000115 RID: 277 RVA: 0x00008B80 File Offset: 0x00006D80
		public GenericPopupView.ResponseData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			int num = reader.ReadArrayHeader();
			GenericPopupView.ResponseData responseData = default(GenericPopupView.ResponseData);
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
