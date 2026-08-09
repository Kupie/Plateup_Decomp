using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x02000039 RID: 57
	public sealed class CostumeChangeIndicator_ResponseDataFormatter : IMessagePackFormatter<CostumeChangeIndicator.ResponseData>, IMessagePackFormatter
	{
		// Token: 0x060000A2 RID: 162 RVA: 0x00006BC4 File Offset: 0x00004DC4
		public void Serialize(ref MessagePackWriter writer, CostumeChangeIndicator.ResponseData value, MessagePackSerializerOptions options)
		{
			writer.WriteArrayHeader(1);
			writer.Write(value.IsComplete);
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x00006BDC File Offset: 0x00004DDC
		public CostumeChangeIndicator.ResponseData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			int num = reader.ReadArrayHeader();
			CostumeChangeIndicator.ResponseData responseData = default(CostumeChangeIndicator.ResponseData);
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
