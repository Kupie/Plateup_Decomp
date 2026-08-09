using System;
using MessagePack;
using MessagePack.Formatters;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x020000D6 RID: 214
	public sealed class StarIncreaseView_ResponseDataFormatter : IMessagePackFormatter<StarIncreaseView.ResponseData>, IMessagePackFormatter
	{
		// Token: 0x06000279 RID: 633 RVA: 0x000137B5 File Offset: 0x000119B5
		public void Serialize(ref MessagePackWriter writer, StarIncreaseView.ResponseData value, MessagePackSerializerOptions options)
		{
			writer.WriteArrayHeader(1);
			writer.Write(value.IsComplete);
		}

		// Token: 0x0600027A RID: 634 RVA: 0x000137CC File Offset: 0x000119CC
		public StarIncreaseView.ResponseData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				throw new InvalidOperationException("typecode is null, struct not supported");
			}
			options.Security.DepthStep(ref reader);
			int num = reader.ReadArrayHeader();
			StarIncreaseView.ResponseData responseData = default(StarIncreaseView.ResponseData);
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
